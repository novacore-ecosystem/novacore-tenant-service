using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class RemoveTenantAppResourceEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/tenant-apps/{id:guid}/resources",
                async (
                    [FromRoute] Guid id,
                    [FromQuery] string? language,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new RemoveTenantAppResourceCommand(
                        id,
                        language);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("TenantApps (Admin)")
            .RequirePermissions(TenancyPermissions.Tenant.Manage)
            .WithSummary("Tenancy_RemoveTenantAppResource")
            .WithDisplayName("Remove Tenant App Resource API")
            .Produces<ApiResponse<Guid>>();
    }
}
