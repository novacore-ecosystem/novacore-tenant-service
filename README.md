# NovaCore Tenant Service

Central control plane for multi-tenancy in the NovaCore ecosystem. It defines **who the tenants are**, **which apps they own** and **how every service reaches their data**.

## Place in NovaCore
**Serves:** `nova-console` (tenants, apps, grants, client keys, subscriptions) and every other service, which asks it how to reach a tenant's data and what the tenant may do.
**Does not own:** users and their daily roles (account service); it sets the ceiling, the account service delegates under it.
**Used by:** `nova-console`, all backend services through gRPC and the shared cache.

> Status: initial skeleton. The structure and one sample flow per kind of operation are in place.

## What it owns

| Concern | Description |
|---|---|
| Tenants | The top-level data boundary: identity, branding, lifecycle |
| Apps | Catalog of front-end applications in the ecosystem |
| Tenant apps | Which apps a tenant may use, with per-app settings and bootstrap content |
| Services | Catalog of back-end services and their default connections |
| Connections | Per-tenant connection overrides, encrypted at rest |
| Settings | Per-tenant, per-service key/value configuration |
| Clients | Public keys that identify a tenant's callers |
| Operators | Accounts that administer this service (until the auth service takes over) |

An **app** is a front end that may call many services. A **service** is a back end that may own a database. The two are modelled separately.

## How other services use it

```
request -> resolve tenant -> cache hit  -> use configuration
                          -> cache miss -> gRPC: TenantGrpcService -> cache -> use configuration
changes -> catalog drops the shared cache and publishes TenantVersionChanged
```

Connection lookup order for a tenant and a service:

1. The tenant's own connection with the requested name.
2. The service's default template (for example one shared PostgreSQL cluster, one database per tenant).

Each service keeps its own host database connection in its own secret store, so it can start without this service.

Secrets travel encrypted with a distribution key that consumers share; the storage keys never leave this service. Each consumer may also keep a short in-process copy (5 minutes by default).

### Consumer integration

A service implements this in its own infrastructure layer, using the shared contract packages:

1. Read `TenantCacheKeys` from the Redis it shares with this service, ignoring a document older than the version marker. Never write these keys.
2. On a miss, call `TenantGrpcService` with the `x-service-key` header (the value of `ServiceAccess__ApiKey`).
3. Decrypt connections and secret settings with `SecretCipher` and the value of `Encryption__DistributionKey`.
4. For a database per tenant, expose the result as an `ITenantStore` and register it with `UseTenantStore<T>()`.

The shared Redis keys must have no prefix (or the identical one), otherwise every lookup goes to gRPC.

## Architecture

Clean Architecture with CQRS. Shared libraries are consumed as `NovaCore.BuildingBlock.*` NuGet packages. The gRPC contract, cache models and cache keys that other services share live in those packages too.

```
src/
  NovaCore.Tenancy.Domain           entities, value objects, business rules
  NovaCore.Tenancy.Application      use cases and contracts
  NovaCore.Tenancy.Persistence      EF Core, PostgreSQL
  NovaCore.Tenancy.Infrastructure   encryption, tokens, caching, messaging
  NovaCore.Tenancy.API              REST and gRPC endpoints
  NovaCore.Tenancy.DbMigrator       schema migration and seeding
tests/
  NovaCore.Tenancy.UnitTests
```

## Getting started

**Requirements:** .NET 10 SDK, PostgreSQL, Redis, Kafka, HashiCorp Vault (optional for local runs).

1. Give NuGet read access to the package feed (a classic token with `read:packages`):

   ```bash
   dotnet nuget add source https://nuget.pkg.github.com/novacore-ecosystem/index.json \
     --name github-nova --username <user> --password <token>
   ```

   If the source already exists, use `dotnet nuget update source github-nova ...`.

2. Build:

   ```bash
   dotnet build NovaCore.Tenancy.slnx
   ```

3. Provide configuration through Vault (`Vault:Address`, `Vault:Token`, `Vault:Paths`) or environment variables. Each `{{name}}` value in `appsettings.json` must be supplied, otherwise startup stops and lists the keys:

   | Key | Purpose |
   |---|---|
   | `ConnectionStrings__DefaultConnection` | This service's PostgreSQL database |
   | `Redis__ConnectionString` | Redis |
   | `Kafka__BootstrapServers` | Kafka brokers |
   | `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens |
   | `Encryption__ActiveKeyId`, `Encryption__Keys__<id>` | AES-256 keys (base64) for stored secrets |
   | `ServiceAccess__ApiKey` | Shared key for service-to-service gRPC calls |
   | `Cors__AllowedOrigins__0` | Browser origins allowed to call the REST API (none by default) |
   | `Encryption__DistributionKey` | AES-256 key (base64) for secrets sent to services |
   | `ASPNETCORE_HTTP_PORT`, `ASPNETCORE_GRPC_PORT` | Listening ports (`8080`, `5002`) |
   | `Seeders__services__processors__seedServices__Items` | Services and default connections to register |
   | `Seeders__operators__processors__seedRootOperator__Username` (and `Email`, `Password`) | First operator, seeded by the migrator |

For personal local values, put them in `appsettings.secret.json` (or `appsettings.<Environment>.secret.json`) next to a project's `appsettings.json`. It is git-ignored and overrides the shared files and environment variables; only Vault overrides it. The migrator copies it to `bin/`, so rebuild clean after deleting it.

4. Create the first EF Core migration, then run the migrator and the API. Seeding is off unless enabled (`Seeders__operators__Enabled`, `Seeders__services__Enabled` and each processor's `Enabled`):

   ```bash
   dotnet ef migrations add Initial -p src/NovaCore.Tenancy.Persistence -s src/NovaCore.Tenancy.Persistence -o Storage/Migrations
   dotnet run --project src/NovaCore.Tenancy.DbMigrator
   dotnet run --project src/NovaCore.Tenancy.API
   ```

Container images (the token needs `read:packages` and is not stored in the image):

```bash
docker build -f src/NovaCore.Tenancy.API/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN -t tenant-service .
docker build -f src/NovaCore.Tenancy.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN -t tenant-migrator .
```

Kubernetes manifests and the release steps are in [deploy/k8s](deploy/k8s/README.md).

## Roadmap

- Complete the management APIs for apps, services, connections and settings.
- Subscription plans and automated tenant provisioning.
- Hand operator accounts over to the auth service.

## Seed data

Data that is not a setting (ids, e-mails, passwords, catalogs) lives next to the processor that reads it: `Seeders/<Group>/Processors/<Processor>/Seeds/{key}.seed.json`. The tracked file keeps the shape with every value empty. Put the real values in `{key}.secret.seed.json` in the same `Seeds` folder (git-ignored, never published); when it exists it replaces the plain file. A processor with many entries may keep several small files. Enabled seeders fail with a message when their values are empty. Each processor is a small program: the processor class at the folder root, `Seeds/` for the json files, `Models/` for the types they are read into.

## Tasks
Open and done work is tracked in `Tasks/README.md`.
