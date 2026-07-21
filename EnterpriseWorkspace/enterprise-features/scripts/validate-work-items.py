#!/usr/bin/env python3
"""Validate a work-items.yaml handoff contract.

Runs two layers of checks so a malformed or logically-broken handoff fails
fast, before any Developer Agent is dispatched:

1. Structural: validate the file against schemas/work-items.schema.json.
2. Semantic (cross-field) checks the schema cannot express:
   - task ids are unique across the whole feature
   - every depends_on entry references a task id that exists
   - no cyclic dependencies
   - approval gate: once status is in-progress/implemented, approved_by and
     approved_at must be set (a human, not the Planning Agent, sets these)

Exit code 0 = valid, non-zero = one or more problems (all reported).

Usage:
    python validate-work-items.py [path/to/work-items.yaml ...]

With no arguments it validates every
features/*/work-items.yaml under enterprise-features/.
"""
from __future__ import annotations

import glob
import json
import os
import sys

try:
    import yaml
except ImportError:  # pragma: no cover
    print("ERROR: PyYAML is required (pip install pyyaml)", file=sys.stderr)
    sys.exit(2)

try:
    from jsonschema import Draft202012Validator
except ImportError:  # pragma: no cover
    print("ERROR: jsonschema is required (pip install jsonschema)", file=sys.stderr)
    sys.exit(2)

REPO_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCHEMA_PATH = os.path.join(REPO_ROOT, "schemas", "work-items.schema.json")
GATED_STATUSES = {"in-progress", "implemented"}


def load_schema() -> dict:
    with open(SCHEMA_PATH, encoding="utf-8") as fh:
        return json.load(fh)


def all_tasks(doc: dict):
    """Yield (repo, task) for every task in the document."""
    for repo, spec in (doc.get("solutions") or {}).items():
        for task in (spec or {}).get("tasks") or []:
            yield repo, task


def semantic_errors(doc: dict) -> list[str]:
    errors: list[str] = []

    # Unique task ids across the whole feature.
    seen: dict[str, str] = {}
    for repo, task in all_tasks(doc):
        tid = task.get("id")
        if tid in seen:
            errors.append(
                f"duplicate task id '{tid}' in '{repo}' (already defined in '{seen[tid]}')"
            )
        else:
            seen[tid] = repo

    known_ids = set(seen)

    # depends_on must reference existing ids.
    for repo, task in all_tasks(doc):
        for dep in task.get("depends_on") or []:
            if dep not in known_ids:
                errors.append(
                    f"task '{task.get('id')}' in '{repo}' depends_on unknown id '{dep}'"
                )

    # Cycle detection across the full dependency graph.
    graph = {
        task["id"]: [d for d in (task.get("depends_on") or []) if d in known_ids]
        for _repo, task in all_tasks(doc)
        if "id" in task
    }
    WHITE, GREY, BLACK = 0, 1, 2
    color = {n: WHITE for n in graph}

    def visit(node: str, stack: list[str]) -> None:
        color[node] = GREY
        for nxt in graph.get(node, []):
            if color.get(nxt) == GREY:
                cycle = " -> ".join(stack[stack.index(nxt):] + [nxt])
                errors.append(f"dependency cycle detected: {cycle}")
            elif color.get(nxt) == WHITE:
                visit(nxt, stack + [nxt])
        color[node] = BLACK

    for node in graph:
        if color[node] == WHITE:
            visit(node, [node])

    # Approval gate.
    if doc.get("status") in GATED_STATUSES:
        if not doc.get("approved_by"):
            errors.append(
                f"status is '{doc.get('status')}' but approved_by is not set "
                "(human approval gate not satisfied)"
            )
        if not doc.get("approved_at"):
            errors.append(
                f"status is '{doc.get('status')}' but approved_at is not set "
                "(human approval gate not satisfied)"
            )

    return errors


def validate_file(path: str, validator: Draft202012Validator) -> list[str]:
    with open(path, encoding="utf-8") as fh:
        doc = yaml.safe_load(fh)

    problems = [
        f"{'/'.join(str(p) for p in e.path) or '<root>'}: {e.message}"
        for e in sorted(validator.iter_errors(doc), key=lambda e: list(e.path))
    ]
    problems.extend(semantic_errors(doc))
    return problems


def main(argv: list[str]) -> int:
    paths = argv[1:] or sorted(
        glob.glob(os.path.join(REPO_ROOT, "features", "*", "work-items.yaml"))
    )
    if not paths:
        print("No work-items.yaml files found to validate.")
        return 0

    validator = Draft202012Validator(load_schema())
    failed = False
    for path in paths:
        rel = os.path.relpath(path, REPO_ROOT)
        problems = validate_file(path, validator)
        if problems:
            failed = True
            print(f"FAIL {rel}")
            for problem in problems:
                print(f"  - {problem}")
        else:
            print(f"OK   {rel}")

    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
