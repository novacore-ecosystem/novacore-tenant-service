using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps;

public sealed record CreateTenantAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class CreateTenantAppClientEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/tenant-apps/{id:guid}/clients", async (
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
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CreateTenantAppClient")
        .WithDisplayName("Create Tenant App Client API")
        .Produces<ApiResponse<TenantAppClientCreatedDto>>();
    }
}
