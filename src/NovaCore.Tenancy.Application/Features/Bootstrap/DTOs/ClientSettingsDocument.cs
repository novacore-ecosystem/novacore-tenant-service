using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

public sealed record ClientSettingsDocument(
    string Version,
    Guid AppId,
    Guid ClientId,
    RegistrationSettings? Registration,
    Guid? TenantId = null);
