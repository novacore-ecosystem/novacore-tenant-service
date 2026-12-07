using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Configurations.DTOs;

public sealed record StoredConnectionDto(
    string Name,
    DataProvider Provider,
    string CipherText);
