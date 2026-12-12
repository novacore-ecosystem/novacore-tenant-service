using NovaCore.Tenancy.Application.Common.Permissions;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantApp;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantApps;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.API.Endpoints.TenantApps;

public sealed record GrantTenantAppRequest(
    Guid AppId,
    DateTime? ExpiresAt);

public sealed record SetTenantAppStatusRequest(
    TenantAppStatus Status,
    DateTime? ExpiresAt);

public sealed record SetTenantAppSettingsRequest(
    RegistrationSettings? Registration,
    BrandingSettings? Branding);

public sealed record SetTenantAppResourceRequest(
    string? ConfigurationJson,
    string? DictionaryJson);

public sealed record CreateTenantAppClientRequest(
    string Name,
    DateTime? ExpiresAt);

public sealed class TenantAppEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/tenants/{tenantId:guid}/apps", async (
            [FromRoute] Guid tenantId,
            [FromBody] GrantTenantAppRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new GrantTenantAppCommand(
                tenantId,
                request.AppId,
                request.ExpiresAt);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_GrantTenantApp")
        .WithDisplayName("Grant Tenant App API")
        .Produces<ApiResponse<Guid>>();

        app.MapGet("/tenants/{tenantId:guid}/apps", async (
            [FromRoute] Guid tenantId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListTenantAppsQuery(tenantId);
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantAppListItemDto[]>.Ok(response);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_ListTenantApps")
        .WithDisplayName("List Tenant Apps API")
        .Produces<ApiResponse<TenantAppListItemDto[]>>();

        app.MapGet("/tenant-apps/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantAppQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<TenantAppDetailDto>.Ok(response);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.View)
        .WithSummary("Tenancy_GetTenantApp")
        .WithDisplayName("Get Tenant App API")
        .Produces<ApiResponse<TenantAppDetailDto>>();

        app.MapPut("/tenant-apps/{id:guid}/status", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantAppStatusRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppStatusCommand(
                id,
                request.Status,
                request.ExpiresAt);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppStatus")
        .WithDisplayName("Set Tenant App Status API")
        .Produces<ApiResponse<Guid>>();

        app.MapPut("/tenant-apps/{id:guid}/settings", async (
            [FromRoute] Guid id,
            [FromBody] SetTenantAppSettingsRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppSettingsCommand(
                id,
                request.Registration,
                request.Branding);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppSettings")
        .WithDisplayName("Set Tenant App Settings API")
        .WithDescription("A section that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();

        app.MapPut("/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromBody] SetTenantAppResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetTenantAppResourceCommand(
                id,
                language,
                request.ConfigurationJson,
                request.DictionaryJson);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_SetTenantAppResource")
        .WithDisplayName("Set Tenant App Resource API")
        .WithDescription("Without a language the content is the fallback. A part that is not sent keeps its current value.")
        .Produces<ApiResponse<Guid>>();

        app.MapDelete("/tenant-apps/{id:guid}/resources", async (
            [FromRoute] Guid id,
            [FromQuery] string? language,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RemoveTenantAppResourceCommand(id, language);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_RemoveTenantAppResource")
        .WithDisplayName("Remove Tenant App Resource API")
        .Produces<ApiResponse<Guid>>();

        app.MapPost("/tenant-apps/{id:guid}/clients", async (
            [FromRoute] Guid id,
            [FromBody] CreateTenantAppClientRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateTenantAppClientCommand(
                id,
                request.Name,
                request.ExpiresAt);
            var response = await sender.Send(command, ct);
            return ApiResponse<TenantAppClientCreatedDto>.Ok(response);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_CreateTenantAppClient")
        .WithDisplayName("Create Tenant App Client API")
        .Produces<ApiResponse<TenantAppClientCreatedDto>>();

        app.MapPut("/tenant-app-clients/{id:guid}/revoke", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RevokeTenantAppClientCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("TenantApps")
        .RequirePermissions(TenancyPermissions.Tenant.Manage)
        .WithSummary("Tenancy_RevokeTenantAppClient")
        .WithDisplayName("Revoke Tenant App Client API")
        .Produces<ApiResponse<Guid>>();
    }
}
