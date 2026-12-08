using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.BuildingBlock.Contract.Grpc.Tenants.V1;

namespace NovaCore.Tenancy.Client;

public static class DependencyInjection
{
    /// <summary>
    /// Resolves tenants from the central catalog.
    /// </summary>
    /// <remarks>
    /// Requires a distributed cache service shared with the catalog.
    /// </remarks>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The service collection</returns>
    public static IServiceCollection AddTenantCatalogClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(TenantCatalogSettings.Section);
        var url = section[nameof(TenantCatalogSettings.Url)]
            ?? throw new InvalidOperationException("TenantCatalog:Url is required.");

        services.Configure<TenantCatalogSettings>(section);
        services.AddGrpcClient<TenantGrpcService.TenantGrpcServiceClient>(
            nameof(TenantGrpcService),
            options => options.Address = new Uri(url));

        services.AddMultiTenancy(configuration);
        services.UseTenantStore<RemoteTenantStore>();
        services.AddSingleton<TenantDocumentReader>();
        services.AddSingleton<ITenantSettingReader, TenantSettingReader>();

        return services;
    }
}
