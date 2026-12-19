using NovaCore.Tenancy.Application.Features.Tenants.Commands.PatchTenantStorage;
using NovaCore.Tenancy.Domain.Tenants.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class PatchTenantStorageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch Tenant Storage API",
        "",
        "## User story",
        "As a platform admin, I change the storage limits of a tenant without sending the whole group.",
        "",
        "## Notes",
        "- Requires permission `tenant:manage`.",
        "- Route values: `id`.",
        "- `quotaBytes` is the total the tenant may store, `maxFileSizeBytes` the largest single file; both in bytes and greater than zero.",
        "- A property that is not sent or is null keeps its current value.",
        "- The largest file cannot exceed the quota.",
        "- Use the reset endpoint to drop the group so the platform defaults apply.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/tenants/{id:guid}/settings/storage", async (
            [FromRoute] Guid id,
            [FromBody] StorageSettings request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchTenantStorageCommand(id, request);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_PatchTenantStorage")
        .WithDisplayName("Patch Tenant Storage API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
