using NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppLanguage;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class PatchTenantAppLanguageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch Tenant App Language API",
        "",
        "## User story",
        "As a tenant admin, I change the default language without sending the whole group.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- A property that is not sent or is null keeps its current value, at any depth.",
        "- Use the reset endpoint to drop the group and inherit again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/tenant-apps/{id:guid}/settings/language", async (
            [FromRoute] Guid id,
            [FromBody] LanguageSettings request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchTenantAppLanguageCommand(id, request);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_PatchTenantAppLanguage")
        .WithDisplayName("Patch Tenant App Language API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
