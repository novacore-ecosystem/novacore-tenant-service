using NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppRegistration;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class ResetTenantAppRegistrationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset Tenant App Registration API",
        "",
        "## User story",
        "As a tenant admin, I drop the registration rules so the level above decides again.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:update`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tenant-apps/{id:guid}/settings/registration", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetTenantAppRegistrationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Update)
        .WithSummary("Tenancy_ResetTenantAppRegistration")
        .WithDisplayName("Reset Tenant App Registration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
