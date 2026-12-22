using NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppLanguage;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.API.Endpoints.Apps.Admin;

public sealed class PatchAppLanguageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch App Language API",
        "",
        "## User story",
        "As a platform admin, I change the default language without sending the whole group.",
        "",
        "## Notes",
        "- Requires permission `tenant-service:apps:manage`.",
        "- Route values: `id`.",
        "- A property that is not sent or is null keeps its current value, at any depth.",
        "- Use the reset endpoint to drop the group and inherit again.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/apps/{id:guid}/settings/language", async (
            [FromRoute] Guid id,
            [FromBody] LanguageSettings request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchAppLanguageCommand(id, request);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Apps (Admin)")
        .RequirePermissions(TenancyPermissions.App.Manage)
        .WithSummary("Tenancy_PatchAppLanguage")
        .WithDisplayName("Patch App Language API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
