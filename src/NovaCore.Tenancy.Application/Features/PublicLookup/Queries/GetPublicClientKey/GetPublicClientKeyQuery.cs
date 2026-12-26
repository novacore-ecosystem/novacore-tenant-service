using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;

namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.GetPublicClientKey;

public sealed record GetPublicClientKeyQuery(
    string TenantCode,
    string AppCode) : IQuery<PublicClientKeyDto>;
