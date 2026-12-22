using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record SetTenantAppStatusRequest(
    TenantAppStatus Status,
    DateTime? ExpiresAt);

public sealed class SetTenantAppStatusEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant App Status API",
        "",
        "## User story",
        "As a platform admin, I change the status or expiry of a tenant app grant.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- `expiresAt` is optional (UTC).",
        "",
        "## Values",
        "- `status`: `Active` | `Suspended` | `Revoked`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/status", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
