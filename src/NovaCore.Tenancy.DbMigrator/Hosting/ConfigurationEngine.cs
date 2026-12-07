using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration.Extensions;
using NovaCore.BuildingBlock.Web.Extensions;
using NovaCore.Tenancy.Infrastructure;
using NovaCore.Tenancy.Persistence;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Hosting;

/// <summary>
/// Composes configuration and services of the migrator.
/// </summary>
public static class ConfigurationEngine
{
    /// <summary>
    /// Loads settings files, environment variables and Vault.
    /// </summary>
    /// <param name="environmentName">Environment name</param>
    /// <returns>The configuration</returns>
    public static async Task<IConfiguration> BuildConfigurationAsync(string environmentName)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        // TEMP-BB: move the Vault loader out of NovaCore.BuildingBlock.Web so console hosts skip the web package
        await builder.AddVaultSecretsAsync();

        return builder.Build();
    }

    /// <summary>
    /// Registers what migration and seeding need.
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The provider</returns>
    public static ServiceProvider BuildServiceProvider(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        services.AddLogging(logging => logging.AddConsole().SetMinimumLevel(LogLevel.Information));
        services.AddSecurity(configuration);
        services.AddPersistence(configuration);
        services.AddMigration(
            configuration,
            workflow => workflow.OnBefore = (context, ct) => MigrateSchemaAsync(context.Services, ct),
            typeof(ConfigurationEngine).Assembly);

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Applies pending EF migrations.
    /// </summary>
    /// <param name="services">Scoped provider</param>
    private static Task MigrateSchemaAsync(
        IServiceProvider services,
        CancellationToken ct = default)
        => services.GetRequiredService<TenancyDbContext>().Database.MigrateAsync(ct);
}
