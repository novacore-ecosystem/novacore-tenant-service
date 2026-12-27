using NovaCore.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record UpdateTenantRequest(
    string Name,
    string? LogoUrl,
    string? FaviconUrl);

public sealed class UpdateTenantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Tenant API",
        "",
        "## User story",
        "As a platform admin, I change a tenant's name, logo or favicon.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:update`.",
        "- Route values: `id`.",
        "- `name` max 200, `logoUrl` and `faviconUrl` max 500.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateTenantRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateTenantCommand(
                id,
                request.Name.Trim(),
                request.LogoUrl?.Trim(),
                request.FaviconUrl?.Trim());
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Update)
        .WithSummary("Tenancy_UpdateTenant")
        .WithDisplayName("Update Tenant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
