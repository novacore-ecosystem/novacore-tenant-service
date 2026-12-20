# 2026-12-003 SSO: retire the operator login
- Status: open
- Created: 2026-12-20
- Done: -
- Commit: -

## Goal
Remove POST /auth/login, the Operator aggregate, the root-operator seeder, the tenancy token issuer and the operators table. Tenancy endpoints keep their TenancyPermissions and accept account tokens.

## Where
API/Endpoints/Authentication, Domain/Operators, Application Auth, DbMigrator Seeders/Operators, Infrastructure Jwt, a migration, docs.

## Reuse check
Shared JWT validation already in place.

## Notes
Direction: local-docs/platform/auth-consolidation.md. Breaking: do it only after every frontend signs in through accounts and the host operator exists (account service task).

## Findings before coding (2026-12-21)
- Frontends already call the account login (nova-console, nova-account, nova-cs, nova-ai-studio). Remaining blockers: JWT keys must match between tenancy and accounts on every environment, and a host operator account must exist in the account service.
- Tenancy keeps its endpoint permissions `tenant:*` and `app:*`; the account service operator role already receives them.
