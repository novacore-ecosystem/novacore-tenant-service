using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record SetTenantAppResourceRequest(
    string? ConfigurationJson,
    string? DictionaryJson);

public sealed class SetTenantAppResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant App Resource API",
        "",
        "## User story",
        "As a tenant admin, I publish tenant specific configuration and dictionary JSON for an app.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
        "- Both values are JSON text and are layered over the app defaults. `language` max 10.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromBody] SetTenantAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppResourceCommand(
                id,
                language,
                request.ConfigurationJson,
                request.DictionaryJson);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppResource")
        .WithDisplayName("Set Tenant App Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .WithDescription("Without a language the content is the fallback. A part that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();
    }
}
