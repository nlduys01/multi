# Dependency Graph

```
CustomerPortal
    → CustomerApi                 (REST, sync)

CustomerApi
    → EventBus                    (publishes domain events, e.g. customer.preference-changed.v1)
    → SQL Database                (persistence)

NotificationService
    → EventBus                    (subscribes to domain events)
    → CustomerApi                 (REST, sync fallback only — see contracts.md circuit-breaker rule)
    → Email/SMS/Push Providers    (external)

Reporting *(referenced, not built in this demo)*
    → Data Warehouse
    → EventBus                    (subscribes for analytics ingestion)
```

## Why this matters to agents
When the Planning Agent sequences work for a cross-repo feature (see
`enterprise-features/features/*/plan.md`), it uses this graph to decide
what can be built in parallel vs. what must wait. For Feature 001:
`NotificationService` can build against the `contracts.md` event schema
immediately (no runtime dependency on `CustomerApi` being deployed), but
end-to-end integration testing does require a shared environment where
`CustomerApi`'s endpoint is live, because `NotificationService`'s
synchronous fallback path calls it directly.
