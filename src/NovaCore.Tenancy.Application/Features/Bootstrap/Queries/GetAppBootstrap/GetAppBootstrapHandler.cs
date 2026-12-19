using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

public sealed class GetAppBootstrapHandler(
    IBootstrapReadService bootstrapReadService,
    AppBootstrapBuilder bootstrapBuilder,
    LanguageResolver languageResolver,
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
        var language = languageResolver.Resolve(
            request.AcceptLanguage,
            AppBootstrapBuilder.FindDefaultLanguage(layers));
        var built = bootstrapBuilder.Build(layers, language.Value);
        var bootstrap = built with
        {
            Version = $"{built.Version}-{language.Value}",
            Language = language.Value,
        };

        return request.KnownVersion == bootstrap.Version
            ? new AppBootstrapResult(true, null)
            : new AppBootstrapResult(false, bootstrap);
    }
}
