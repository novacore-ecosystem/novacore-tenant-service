using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppClients;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class ListTenantAppClientsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tenant App Clients API",
        "",
        "## User story",
        "As a platform admin, I list the client keys of a tenant app so I can act in its context.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:view`.",
        "- Route values: `id` is the tenant app id.",
        "- Only the public key is returned; revoked keys are listed with their status.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/clients", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantAppClientsQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantAppClientListItemDto[]>.Ok(response);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_ListTenantAppClients")
        .WithDisplayName("List Tenant App Clients API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantAppClientListItemDto[]>>();
    }
}
