using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record SetTenantAppStatusRequest(
    TenantAppStatus Status,
    DateTime? ExpiresAt);

public sealed class SetTenantAppStatusEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/tenant-apps/{id:guid}/status",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetTenantAppStatusRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetTenantAppStatusCommand(
                        id,
                        request.Status,
                        request.ExpiresAt);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("TenantApps (Admin)")
            .RequirePermissions(TenancyPermissions.Tenant.Manage)
            .WithSummary("Tenancy_SetTenantAppStatus")
            .WithDisplayName("Set Tenant App Status API")
            .Produces<ApiResponse<Guid>>();
    }
}
