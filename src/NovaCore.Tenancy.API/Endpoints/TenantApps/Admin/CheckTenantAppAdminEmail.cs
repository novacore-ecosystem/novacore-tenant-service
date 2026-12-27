using NovaCore.Tenancy.Application.Features.TenantApps.Queries.CheckTenantAppAdminEmail;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed class CheckTenantAppAdminEmailEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Check Tenant App Admin Email API",
        "",
        "## User story",
        "As a platform admin, I check an email before I invite it as an admin.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:invite-admin`.",
        "- Route values: `id` is the tenant app id.",
        "",
        "## Values",
        "```",
        "Available, Invited, Admin, Taken",
        "```",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/tenant-apps/{id:guid}/admins/email-check", async (
            [FromRoute] Guid id,
            [FromQuery] string? email,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new CheckTenantAppAdminEmailQuery(id, email ?? string.Empty);
            var state = await sender.Send(query, ct);
            return ApiResponse<string>.Ok(state);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.InviteAdmin)
        .WithSummary("Tenancy_CheckTenantAppAdminEmail")
        .WithDisplayName("Check Tenant App Admin Email API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<string>>();
    }
}
