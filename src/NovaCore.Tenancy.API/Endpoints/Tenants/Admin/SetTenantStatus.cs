using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantStatus;
using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record SetTenantStatusRequest(TenantStatus Status);

public sealed class SetTenantStatusEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant Status API",
        "",
        "## User story",
        "As a platform admin, I activate, suspend or disable a tenant.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- Raises the tenant version, so cached configuration is refreshed.",
        "",
        "## Values",
        "`status`: `Active`, `Suspended`, `Disabled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}/status", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantStatusRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantStatusCommand(id, request.Status);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantStatus")
        .WithDisplayName("Set Tenant Status API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
