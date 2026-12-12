using MediatR;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

/// <summary>
/// Refreshes the cached client settings after a request that changed them.
/// </summary>
public sealed class ClientSettingsRefreshBehavior<TRequest, TResponse>(
    ClientSettingsRefresher refresher) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        var response = await next(ct);

        if (request is IAffectsClientSettings affecting)
            await refresher.RefreshAsync(affecting.Scope, ct);

        return response;
    }
}
