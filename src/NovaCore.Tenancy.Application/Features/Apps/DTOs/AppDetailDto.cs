namespace NovaCore.Tenancy.Application.Features.Apps.DTOs;

public sealed record AppDetailDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    int Revision,
    string SettingsJson,
    string?[] Languages);
