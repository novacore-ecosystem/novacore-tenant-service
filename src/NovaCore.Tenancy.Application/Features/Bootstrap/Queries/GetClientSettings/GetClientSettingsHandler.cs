using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetClientSettings;

public sealed class GetClientSettingsHandler(
    ClientSettingsRefresher refresher)
    : IQueryHandler<GetClientSettingsQuery, ClientSettingsDocument>
{
    public async Task<ClientSettingsDocument> Handle(
        GetClientSettingsQuery request,
        CancellationToken ct = default)
    {
        var isKnownFormat = ClientPublicKey.IsValid(request.ClientKey);
        if (!isKnownFormat)
            throw new NotFoundException("Client", "unknown");

        return await refresher.RefreshClientAsync(request.ClientKey, ct)
            ?? throw new NotFoundException("Client", "unknown");
    }
}
