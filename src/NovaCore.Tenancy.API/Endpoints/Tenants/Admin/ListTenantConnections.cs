using NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenantConnections;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class ListTenantConnectionsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tenant Connections API",
        "",
        "## User story",
        "As a platform admin, I see which database connections a tenant has and whether they were checked.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view-connections`.",
        "- Route values: `id`. 404 when the tenant does not exist.",
        "- The connection string is never returned in full: only a masked form (`***` plus the last 3 characters).",
        "- `lastCheckStatus` is null until the connection is checked, and is cleared when the connection string changes.",
        "",
        "## Values",
        "- `provider`: `PostgreSql` | `MongoDb` | `Redis` | `SqlServer` | `Oracle` | `Other`",
        "- `lastCheckStatus`: `Succeeded` | `Failed`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenants/{id:guid}/connections", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantConnectionsQuery(id);
            var items = await sender.Send(query, ct);
            return ApiResponse<TenantConnectionDto[]>.Ok(items);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.ViewConnections)
        .WithSummary("Tenancy_ListTenantConnections")
        .WithDisplayName("List Tenant Connections API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantConnectionDto[]>>();
    }
}
