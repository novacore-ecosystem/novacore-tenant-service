using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

public sealed record GetAppBootstrapQuery(
    string ClientKey,
    string? AcceptLanguage,
    string? KnownVersion) : IQuery<AppBootstrapResult>;

public sealed record AppBootstrapResult(
    bool NotModified,
    AppBootstrapDto? Bootstrap);
