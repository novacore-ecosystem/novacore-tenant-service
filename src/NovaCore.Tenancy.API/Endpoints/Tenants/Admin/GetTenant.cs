using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenant;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class GetTenantEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/tenants/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var response = await sender.Send(
                        new GetTenantQuery(id),
                        ct);
                    return ApiResponse<TenantDetailDto>.Ok(response);
                })
            .WithTags("Tenants (Admin)")
            .RequirePermissions(TenancyPermissions.Tenant.View)
            .WithSummary("Tenancy_GetTenant")
            .WithDisplayName("Get Tenant API")
            .Produces<ApiResponse<TenantDetailDto>>();
    }
}
