using NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record CheckTenantConnectionRequest(
    string ServiceCode,
    string Name,
    ConnectionPartsInput? Parts = null);

public sealed class CheckTenantConnectionEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Check Tenant Connection API",
        "",
        "## User story",
        "As a platform admin, I test that a tenant's database connection works before I initialize it.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:update-connections`.",
        "- Route values: `id`.",
        "- Send `parts` to test the values of a form without saving anything; a missing password falls back to the stored one. Without `parts` the saved connection is tested and the result is recorded on it.",
        "- Opens a real connection (5 seconds limit). Only `PostgreSql` can be tested today; other providers answer `Failed`.",
        "- The result is stored on the connection (`Succeeded` or `Failed`, time, short reason) and cleared when the connection string changes.",
        "- 404 when `parts` is not sent and the tenant has no such connection.",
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
                request.Name,
                request.Parts);
            var result = await sender.Send(command, ct);
            return ApiResponse<ConnectionCheckResultDto>.Ok(result);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.UpdateConnections)
        .WithSummary("Tenancy_CheckTenantConnection")
        .WithDisplayName("Check Tenant Connection API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ConnectionCheckResultDto>>();
    }
}
