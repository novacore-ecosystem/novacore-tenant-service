using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps;

public sealed class RevokeTenantAppClientEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/tenant-app-clients/{id:guid}/revoke", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RevokeTenantAppClientCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_RevokeTenantAppClient")
        .WithDisplayName("Revoke Tenant App Client API")
        .Produces<ApiResponse<Guid>>();
    }
}
