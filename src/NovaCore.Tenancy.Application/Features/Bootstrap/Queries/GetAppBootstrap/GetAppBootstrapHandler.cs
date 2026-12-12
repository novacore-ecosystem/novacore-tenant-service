using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

public sealed class GetAppBootstrapHandler(
    IBootstrapReadService bootstrapReadService,
    AppBootstrapBuilder bootstrapBuilder,
    TimeProvider timeProvider) : IQueryHandler<GetAppBootstrapQuery, AppBootstrapResult>
{
    public async Task<AppBootstrapResult> Handle(
        GetAppBootstrapQuery request,
        CancellationToken ct = default)
    {
        var layers = await bootstrapReadService.FindLayersAsync(
            ClientPublicKey.Create(request.ClientKey),
            timeProvider.GetUtcNow().UtcDateTime,
            ct)
            ?? throw new UnauthorizedException();

        var bootstrap = bootstrapBuilder.Build(layers, request.Language);

        return request.KnownVersion == bootstrap.Version
            ? new AppBootstrapResult(true, null)
            : new AppBootstrapResult(false, bootstrap);
    }
}
