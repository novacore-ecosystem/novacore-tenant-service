using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public record SetTenantConnectionRequest(
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string ConnectionString);

public sealed class SetTenantConnectionEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/tenants/{id:guid}/connections",
                async (
                    [FromRoute] Guid id,
                    [FromBody] SetTenantConnectionRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetTenantConnectionCommand(
                        id,
                        request.ServiceCode,
                        request.Name,
                        request.Provider,
                        request.ConnectionString);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Tenants (Admin)")
            .RequirePermissions(TenancyPermissions.Tenant.Manage)
            .WithSummary("Tenancy_SetTenantConnection")
            .WithDisplayName("Set Tenant Connection API")
            .Produces<ApiResponse<Guid>>();
    }
}
