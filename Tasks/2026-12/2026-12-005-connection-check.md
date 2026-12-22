# 2026-12-005 Connection check endpoint with persisted result flag
- Status: pending
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
Root-only endpoint that tests a per-service connection string and stores the result (ok/failed, time) per tenant+service; init/re-run events skip when the last check is not ok.

## Where
tenant service API + persistence

## Reuse check
-

## Notes
Console task 2026-12-008 depends on this.

Survey 2026-12-22: no connection-check endpoint and no persisted check flag exist (only SetTenantConnection). Open questions for the owner: (1) per-provider test (Postgres only now) done by the tenant service itself or by the target service; (2) where the flag lives (new column on the tenant connection). Marked pending until confirmed.
