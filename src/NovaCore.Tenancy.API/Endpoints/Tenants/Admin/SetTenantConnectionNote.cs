using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnectionNote;

namespace NovaCore.Tenancy.API.Endpoints.Tenants.Admin;

public sealed record SetTenantConnectionNoteRequest(
    string ServiceCode,
    string Name,
    string? Note);

public sealed class SetTenantConnectionNoteEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Set Tenant Connection Note API",
        "",
        "## User story",
        "As a platform admin, I keep a note on a tenant's database connection.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:tenants:update-connections`.",
        "- Route values: `id`.",
        "- Changes only the note: the connection string and its check result stay, and services are not notified.",
        "- Up to 500 characters; blank text clears the note.",
        "- 404 when the tenant has no such connection.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/tenants/{id:guid}/connections/note", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantConnectionNoteRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantConnectionNoteCommand(
                id,
                request.ServiceCode,
                request.Name,
                request.Note);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Tenants (Admin)")
        .RequirePermissions(TenancyPermissions.Tenant.UpdateConnections)
        .WithSummary("Tenancy_SetTenantConnectionNote")
        .WithDisplayName("Set Tenant Connection Note API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
