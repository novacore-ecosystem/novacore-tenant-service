using NovaCore.Tenancy.Application.Features.Tenants.Commands.InitializeTenant;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed class InitializeTenantEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Initialize Tenant API",
        "",
        "## User story",
        "As a platform admin, I ask the services to prepare a tenant's databases after its connections work.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:initialize`.",
        "- Route values: `id`.",
        "- Accepted only when the tenant has connections and every one passed its last check; otherwise 409.",
        "- Publishes one event on the shared tenant-initialize topic. Services apply it in the background and may be asked again: seeding is an upsert.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenants/{id:guid}/initialize", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new InitializeTenantCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Initialize)
        .WithSummary("Tenancy_InitializeTenant")
        .WithDisplayName("Initialize Tenant API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
