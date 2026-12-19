using NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppSettings;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record SetAppSettingsRequest(
    RegistrationSettings? Registration,
    BrandingSettings? Branding);

public sealed class SetAppSettingsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set App Settings API",
        "",
        "## User story",
        "As a platform admin, I set the registration and branding defaults of an application.",
        "",
        "## Notes",
        "- Requires permission `app:manage`.",
        "- Route values: `id`.",
        "- Tenant app settings can override these per tenant.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/apps/{id:guid}/settings", async (
            [FromRoute] Guid id,
            [FromBody] SetAppSettingsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetAppSettingsCommand(
                id,
                request.Registration,
                request.Branding);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_SetAppSettings")
        .WithDisplayName("Set App Settings API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("A section that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();
    }
}
