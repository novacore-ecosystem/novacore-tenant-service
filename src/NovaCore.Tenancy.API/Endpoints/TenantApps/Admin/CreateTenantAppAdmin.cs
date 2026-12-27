using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppAdmin;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record CreateTenantAppAdminRequest(
    string Email,
    string Name);

public sealed class CreateTenantAppAdminEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Tenant App Admin API",
        "",
        "## User story",
        "As a platform admin, I give a new tenant an account that can sign in to manage its own accounts.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:invite-admin`.",
        "- Route values: `id` is the tenant app id. The app must be active.",
        "- The static roles of the app are seeded first and the call waits for the account service; the account is created only when the `system_admin` role exists.",
        "- Calling again for an admin who has not accepted yet sends a new invitation code.",
        "- The new account is invited: a code is emailed so the admin sets the password. The email must not have another account.",
        "- An app can have many admins.",
        "- Returns the id of the new account.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/tenant-apps/{id:guid}/admins", async (
            [FromRoute] Guid id,
            [FromBody] CreateTenantAppAdminRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTenantAppAdminCommand(
                id,
                request.Email,
                request.Name);
            var accountId = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(accountId);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.InviteAdmin)
        .WithSummary("Tenancy_CreateTenantAppAdmin")
        .WithDisplayName("Create Tenant App Admin API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
