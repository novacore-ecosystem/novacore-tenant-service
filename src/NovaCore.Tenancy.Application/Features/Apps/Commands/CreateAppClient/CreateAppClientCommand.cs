using NovaCore.Tenancy.Application.Features.Apps.DTOs;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;

public sealed record CreateAppClientCommand(
    Guid AppId,
    string Name,
    DateTime? ExpiresAt) : ICommand<AppClientCreatedDto>;
