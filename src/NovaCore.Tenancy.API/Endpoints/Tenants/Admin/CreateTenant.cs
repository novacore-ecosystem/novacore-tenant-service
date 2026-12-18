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
        "As a user with the right permission, I can create tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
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
