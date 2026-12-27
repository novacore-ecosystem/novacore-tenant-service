using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppAdmins;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class ListTenantAppAdminsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Tenant App Admins API",
        "",
        "## User story",
        "As a platform admin, I see who administers an app of a tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id` is the tenant app id.",
        "- `status` is the account status; `Invited` means the invitation is not accepted yet.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/admins", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantAppAdminsQuery(id);
            var admins = await sender.Send(query, ct);
            return ApiResponse<TenantAppAdminDto[]>.Ok(admins);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_ListTenantAppAdmins")
        .WithDisplayName("List Tenant App Admins API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantAppAdminDto[]>>();
    }
}
