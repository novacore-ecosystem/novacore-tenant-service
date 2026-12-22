# 2026-12-006 Return sensitive config values masked
- Status: pending
- Created: 2026-12-22
- Done: -
- Commit: -

## Goal
Tenant/app-tenant configuration reads return masked values for connection strings, tokens, passwords; updates apply only to keys present with a new value.

## Where
tenant service application layer

## Reuse check
Uses building-blocks 2026-12-005.

## Notes
Console task 2026-12-009 depends on this.

Survey 2026-12-22: TenantDetailDto and list DTOs carry no connection string; the only free-form sensitive carrier is TenantAppDetailDto.SettingsJson (and app-level equivalents). Needs the owner's decision on which keys count as sensitive (name rule: password, secret, token, key, connectionstring?) before masking SettingsJson with SecretMask.
