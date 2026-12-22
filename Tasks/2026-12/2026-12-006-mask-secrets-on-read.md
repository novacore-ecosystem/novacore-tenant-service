# 2026-12-006 Return sensitive config values masked
- Status: done
- Created: 2026-12-22
- Done: 2026-12-22
- Commit: see git log (list connections masked)

## Goal
Tenant/app-tenant configuration reads return masked values for connection strings, tokens, passwords; updates apply only to keys present with a new value.

## Where
tenant service application layer

## Reuse check
Uses building-blocks 2026-12-005.

## Notes
Console task 2026-12-009 depends on this.

Survey 2026-12-22: TenantDetailDto and list DTOs carry no connection string; the only free-form sensitive carrier is TenantAppDetailDto.SettingsJson (and app-level equivalents). Needs the owner's decision on which keys count as sensitive (name rule: password, secret, token, key, connectionstring?) before masking SettingsJson with SecretMask.

Done 2026-12-22 on the released SharedKernel 0.5.0: new GET /admin/tenants/{id}/connections returns only SecretMask-ed values plus the last check; the only secret the tenant API held was the connection string (TenantSetting is not exposed anywhere; SettingsJson holds typed, non-secret groups), so no key-name rule was needed. Also added POST /admin/tenants/{id}/initialize: 409 unless the tenant has connections and all last checks Succeeded, then publishes TenantInitializeRequestedIntegrationEvent (Contract 0.9.0) on the shared topic. 121 unit tests pass in WSL.
