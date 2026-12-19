using NovaCore.Tenancy.Application.Features.Tenants.Commands.ResetTenantStorage;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class ResetTenantStorageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset Tenant Storage API",
        "",
        "## User story",
        "As a platform admin, I drop the storage limits of a tenant so the platform defaults apply.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/tenants/{id:guid}/settings/storage", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetTenantStorageCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_ResetTenantStorage")
        .WithDisplayName("Reset Tenant Storage API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
