using NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record CheckTenantConnectionRequest(
    string ServiceCode,
    string Name);

public sealed class CheckTenantConnectionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Check Tenant Connection API",
        "",
        "## User story",
        "As a platform admin, I test that a tenant's database connection works before I initialize it.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id`.",
        "- Opens a real connection (5 seconds limit). Only `PostgreSql` can be tested today; other providers answer `Failed`.",
        "- The result is stored on the connection (`Succeeded` or `Failed`, time, short reason) and cleared when the connection string changes.",
        "- 404 when the tenant has no such connection.",
        "",
        "## Values",
        "- `status`: `Succeeded` | `Failed`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenants/{id:guid}/connections/check", async (
            [FromRoute] Guid id,
            [FromBody] CheckTenantConnectionRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CheckTenantConnectionCommand(
                id,
                request.ServiceCode,
                request.Name);
            var result = await sender.Send(command, ct);
            return ApiResponse<ConnectionCheckResultDto>.Ok(result);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CheckTenantConnection")
        .WithDisplayName("Check Tenant Connection API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConnectionCheckResultDto>>();
    }
}
