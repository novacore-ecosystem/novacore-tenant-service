using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Domain.Enums;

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
        "As a user with the right permission, I can set tenant app status.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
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
