namespace NovaCore.Tenancy.Application.Features.Configurations.DTOs;

public sealed record StoredSettingDto(
    string Key,
    string Value,
    bool IsSecret,
    bool IsServiceSpecific);
