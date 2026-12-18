using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record CreateTenantAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class CreateTenantAppClientEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tenant App Client API",
        "",
        "## User story",
        "As a user with the right permission, I can create tenant app client.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenant-apps/{id:guid}/clients", async (
            [FromRoute] Guid id,
            [FromBody] CreateTenantAppClientRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTenantAppClientCommand(
                id,
                request.Name,
                request.ExpiresAt);
            var response = await sender.Send(command, ct);
            return ApiResponse<TenantAppClientCreatedDto>.Ok(response);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CreateTenantAppClient")
        .WithDisplayName("Create Tenant App Client API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<TenantAppClientCreatedDto>>();
    }
}
