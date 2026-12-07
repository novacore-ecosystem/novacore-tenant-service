using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration.Extensions;
using NovaCore.Tenancy.DbMigrator.Hosting;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
var configuration = await ConfigurationEngine.BuildConfigurationAsync(environmentName);

await using var provider = ConfigurationEngine.BuildServiceProvider(configuration);
var logger = provider.GetRequiredService<ILogger<Program>>();

logger.LogInformation("Tenancy.DbMigrator starting (environment: {Environment})", environmentName);

var succeeded = await provider.RunMigrationsAsync();
if (!succeeded)
{
    logger.LogCritical("Tenancy.DbMigrator failed");
    return 1;
}

logger.LogInformation("Tenancy.DbMigrator completed");
return 0;
