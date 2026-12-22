# 2026-12-005 Connection check endpoint with persisted result flag
- Status: done
- Created: 2026-12-22
- Done: 2026-12-22
- Commit: 97d4c20, d9585bc, e166078, d4ee3f5, 4ab5c92

## Goal
Root-only endpoint that tests a per-service connection string and stores the result (ok/failed, time) per tenant+service; init/re-run events skip when the last check is not ok.

## Where
tenant service API + persistence

## Reuse check
-

## Notes
Console task 2026-12-008 depends on this.

Survey 2026-12-22: no connection-check endpoint and no persisted check flag exist (only SetTenantConnection). Open questions for the owner: (1) per-provider test (Postgres only now) done by the tenant service itself or by the target service; (2) where the flag lives (new column on the tenant connection). Marked pending until confirmed.

Decided by Claude 2026-12-22 (owner away): the tenant service tests the connection itself (Npgsql, SELECT 1, 5s) and stores LastCheckStatus/At/Error on the connection; a repoint clears it. Endpoint POST /admin/tenants/{id}/connections/check (permission tenant:manage). InitSchema regenerated (still the single migration). Not done: an endpoint that LISTS connections with their check status (needs masked values, see 2026-12-006). Consumers (account init event) must skip when LastCheckStatus is not Succeeded. 115 unit tests pass in WSL.
