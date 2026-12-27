using NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record UpdateAppRequest(
    string Name,
    string? Description,
    bool IsActive);

public sealed class UpdateAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update App API",
        "",
        "## User story",
        "As a platform admin, I rename an application, change its description or switch it on or off.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:update`.",
        "- Route values: `id`.",
        "- `isActive` false blocks new grants to tenants (grant returns 409).",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/apps/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateAppRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UpdateAppCommand(
                id,
                request.Name,
                request.Description,
                request.IsActive);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Update)
        .WithSummary("Tenancy_UpdateApp")
        .WithDisplayName("Update App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
