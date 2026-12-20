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
