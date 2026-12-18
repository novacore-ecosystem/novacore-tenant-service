using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;
using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record SetTenantAppSettingsRequest(
    RegistrationSettings? Registration,
    BrandingSettings? Branding);

public sealed class SetTenantAppSettingsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant App Settings API",
        "",
        "## User story",
        "As a user with the right permission, I can set tenant app settings.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/settings", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantAppSettingsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppSettingsCommand(
                id,
                request.Registration,
                request.Branding);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppSettings")
        .WithDisplayName("Set Tenant App Settings API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("A section that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();
    }
}
