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
        "As a user with the right permission, I can update tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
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
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_UpdateTenant")
        .WithDisplayName("Update Tenant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
