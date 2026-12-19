using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using MediatR;

using NovaCore.BuildingBlock.Application;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.Configurations.Common;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="defaultLanguage">Language used when a read request names none that is supported</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        string defaultLanguage)
    {
        services.AddSingleton(new LanguageResolver(defaultLanguage));

        services
            .AddUseCases()
            .AddApplicationBehaviors()
            .AddFeatureServices();

        return services;
    }

    /// <summary>
    /// Registers handlers and validators
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUseCases(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }

    /// <summary>
    /// Registers logic shared by several handlers
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddFeatureServices(
        this IServiceCollection services)
    {
        services.AddScoped<TenantChangePublisher>();
        services.AddScoped<TenantConfigurationBuilder>();
        services.AddScoped<AppBootstrapBuilder>();
        services.AddScoped<ClientSettingsRefresher>();
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ClientSettingsRefreshBehavior<,>));
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
