using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppFirstAdmin;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record CreateTenantAppFirstAdminRequest(
    string Email,
    string Name);

public sealed class CreateTenantAppFirstAdminEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tenant App First Admin API",
        "",
        "## User story",
        "As a platform admin, I give a new tenant an account that can sign in to manage its own accounts.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id` is the tenant app id. The app must be active.",
        "- The static roles of the app are seeded first and the call waits for the account service; the account is created only when the `system_admin` role exists.",
        "- Calling again for an admin who has not accepted yet sends a new invitation code.",
        "- The new account is invited: a code is emailed so the admin sets the password. The email must not have an account yet.",
        "- Returns the id of the new account.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenant-apps/{id:guid}/first-admin", async (
            [FromRoute] Guid id,
            [FromBody] CreateTenantAppFirstAdminRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTenantAppFirstAdminCommand(
                id,
                request.Email,
                request.Name);
            var accountId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(accountId);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CreateTenantAppFirstAdmin")
        .WithDisplayName("Create Tenant App First Admin API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
