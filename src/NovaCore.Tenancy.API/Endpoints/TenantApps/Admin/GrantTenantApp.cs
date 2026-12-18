using NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record GrantTenantAppRequest(
    Guid AppId,
    DateTime? ExpiresAt);

public sealed class GrantTenantAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Grant Tenant App API",
        "",
        "## User story",
        "As a user with the right permission, I can grant tenant app.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `tenantId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenants/{tenantId:guid}/apps", async (
            [FromRoute] Guid tenantId,
            [FromBody] GrantTenantAppRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new GrantTenantAppCommand(
                tenantId,
                request.AppId,
                request.ExpiresAt);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_GrantTenantApp")
        .WithDisplayName("Grant Tenant App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
