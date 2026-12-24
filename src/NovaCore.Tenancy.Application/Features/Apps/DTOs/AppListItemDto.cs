namespace NovaCore.Tenancy.Application.Features.Apps.DTOs;

public sealed record AppListItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    bool IsSystem,
    DateTime CreatedAt,
    int Revision);
