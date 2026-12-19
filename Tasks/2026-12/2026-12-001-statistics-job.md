# 2026-12-001 Statistics job: scheduled message and per-tenant consumers
- Status: open
- Created: 2026-12-19
- Done: -
- Commit: -

## Goal
Hard-to-count stats (user counts and similar) are produced by a job that publishes a stats message every X time; each service consumes it and its tenant updates its own stats.

## Where
Scheduler in the tenant service, a stats topic, a consumer in each service. Tenants that were down catch up when they return; messages older than a tenant's creation date are skipped.

## Reuse check
Check the building blocks for scheduling (BackgroundJobs) and messaging (Messaging.Kafka, Inbox) first.

## Notes
Until then the console shows user counts with a manual refresh button.
