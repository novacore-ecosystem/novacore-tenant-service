using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record SetTenantConnectionRequest(
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string ConnectionString);

public sealed class SetTenantConnectionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant Connection API",
        "",
        "## User story",
        "As a platform admin, I set the database connection a tenant uses for one service.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- `serviceCode` and the connection `name` must be valid codes, and the service must exist (404 otherwise).",
        "- `connectionString` is required (max 2000) and is stored encrypted.",
        "",
        "## Values",
        "- `provider`: `PostgreSql` | `MongoDb` | `Redis` | `SqlServer` | `Oracle` | `Other`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}/connections", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantConnectionRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantConnectionCommand(
                id,
                request.ServiceCode,
                request.Name,
                request.Provider,
                request.ConnectionString);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantConnection")
        .WithDisplayName("Set Tenant Connection API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
