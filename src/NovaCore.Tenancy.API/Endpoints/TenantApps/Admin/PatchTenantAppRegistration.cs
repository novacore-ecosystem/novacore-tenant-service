using NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppRegistration;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class PatchTenantAppRegistrationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch Tenant App Registration API",
        "",
        "## User story",
        "As a tenant admin, I change some registration rules without sending the whole group.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- A property that is not sent or is null keeps its current value, at any depth.",
        "- Use the reset endpoint to drop the group and inherit again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/tenant-apps/{id:guid}/settings/registration", async (
            [FromRoute] Guid id,
            [FromBody] RegistrationSettings request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchTenantAppRegistrationCommand(id, request);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_PatchTenantAppRegistration")
        .WithDisplayName("Patch Tenant App Registration API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
