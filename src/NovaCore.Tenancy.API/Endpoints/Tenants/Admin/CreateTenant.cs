using NovaCore.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record CreateTenantRequest(
    string Code,
    string Name,
    string? LogoUrl,
    string? FaviconUrl);

public sealed class CreateTenantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tenant API",
        "",
        "## User story",
        "As a platform admin, I create a tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- `code` must be a valid tenant code and unique (409 when taken). `name` max 200, `logoUrl` and `faviconUrl` max 500.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenants", async (
            [FromBody] CreateTenantRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTenantCommand(
                request.Code.Trim(),
                request.Name.Trim(),
                request.LogoUrl?.Trim(),
                request.FaviconUrl?.Trim());
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CreateTenant")
        .WithDisplayName("Create Tenant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
