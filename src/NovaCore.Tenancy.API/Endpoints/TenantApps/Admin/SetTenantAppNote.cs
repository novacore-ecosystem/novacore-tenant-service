using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppNote;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps.Admin;

public sealed record SetTenantAppNoteRequest(string? Note);

public sealed class SetTenantAppNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant App Note API",
        "",
        "## User story",
        "As a platform admin, I keep a note on an app a tenant holds.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:manage`.",
        "- Route values: `id` is the tenant app id.",
        "- Changes only the note; the configuration revision stays and clients are not notified.",
        "- Up to 500 characters; blank text clears the note.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenant-apps/{id:guid}/note", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantAppNoteRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppNoteCommand(
                id,
                request.Note);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppNote")
        .WithDisplayName("Set Tenant App Note API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
