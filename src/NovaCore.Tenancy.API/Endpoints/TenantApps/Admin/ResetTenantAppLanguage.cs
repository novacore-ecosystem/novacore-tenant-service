using NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppLanguage;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class ResetTenantAppLanguageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset Tenant App Language API",
        "",
        "## User story",
        "As a tenant admin, I drop the language rules so the level above decides again.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:update`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tenant-apps/{id:guid}/settings/language", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetTenantAppLanguageCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Update)
        .WithSummary("Tenancy_ResetTenantAppLanguage")
        .WithDisplayName("Reset Tenant App Language API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
