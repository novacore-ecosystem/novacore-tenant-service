# 2026-12-004 Verify per-request DB switch and two-layer cache
- Status: open
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
Confirm the tenant service and its consumers switch Postgres DB per request without restart: redis (4h, gRPC refresh on miss) + 3 min in-memory per instance, fallback to redis then gRPC.

## Where
tenant service config distribution, BuildingBlock.MultiTenancy*

## Reuse check
Read local-docs/architecture/tenant-configuration.md; consumers implement their own lookup.

## Notes
Owner statement: already done; verify by reading code/tests and fix gaps.

Survey 2026-12-22: tenant config distribution (Redis, gRPC on miss, ConfigurationBuilder) exists; connection strings are stored encrypted (SetTenantConnection) and only served to services via gRPC. NOT yet verified: the 3 minute per-instance in-memory layer and DB switch without restart in each consumer (no consumer code read). Needs a dedicated read of BuildingBlock.MultiTenancy* and each service's ITenantStore before claiming it works. Left open for the owner's next session.
