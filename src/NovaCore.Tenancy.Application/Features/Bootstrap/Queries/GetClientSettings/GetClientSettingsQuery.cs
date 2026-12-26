using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetClientSettings;

public sealed record GetClientSettingsQuery(string ClientKey) : IQuery<ClientSettingsDocument>;
