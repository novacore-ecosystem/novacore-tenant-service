using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed record CreateAppRequest(
    string Code,
    string Name,
    string? Description);

public sealed class CreateAppEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create App API",
        "",
        "## User story",
        "As a platform admin, I register a new application that tenants can be granted.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:create`.",
        "- `code` is unique; creating a duplicate returns 409. `name` max 200, `description` max 1000.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/apps", async (
            [FromBody] CreateAppRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateAppCommand(
                request.Code,
                request.Name,
                request.Description);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Create)
        .WithSummary("Tenancy_CreateApp")
        .WithDisplayName("Create App API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
