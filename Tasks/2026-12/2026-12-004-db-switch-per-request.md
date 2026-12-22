# 2026-12-004 Verify per-request DB switch and two-layer cache
- Status: done
- Created: 2026-12-22
- Done: 2026-12-22
- Commit: 2e7e3d3 (+ building-blocks ef07068)

## Goal
Confirm the tenant service and its consumers switch Postgres DB per request without restart: redis (4h, gRPC refresh on miss) + 3 min in-memory per instance, fallback to redis then gRPC.

## Where
tenant service config distribution, BuildingBlock.MultiTenancy*

## Reuse check
Read local-docs/architecture/tenant-configuration.md; consumers implement their own lookup.

## Notes
Owner statement: already done; verify by reading code/tests and fix gaps.

Survey 2026-12-22: tenant config distribution (Redis, gRPC on miss, ConfigurationBuilder) exists; connection strings are stored encrypted (SetTenantConnection) and only served to services via gRPC. NOT yet verified: the 3 minute per-instance in-memory layer and DB switch without restart in each consumer (no consumer code read). Needs a dedicated read of BuildingBlock.MultiTenancy* and each service's ITenantStore before claiming it works. Left open for the owner's next session.

Verified 2026-12-22 (WSL, dotnet test): MultiTenancy.Tests 38/38 incl. DbContext_ConnectsToTheCurrentTenantsDatabase and DataSourceCache; Grpc.Tests 36/36. Flow per request: tenant middleware -> GrpcTenantStore (in-memory 3 min, was 45s -> changed) -> shared Redis document (tenant service writes, TTL now 4h, was 12h) -> gRPC on miss -> connection resolver per DbContext. A connection change is picked up when the in-memory entry expires (<= 3 min) without restart; a Version bump marker makes older Redis documents a miss. All 7 Postgres services (account, ai, chat, content, inventory, notification, product) register the same Optional mode + gRPC store behind MultiTenancy:Enabled; storage is Required. Residual: the version-changed event does not evict the in-memory entry on the request path (only TenantContext background runners hold the invalidator); acceptable at 3 min.
