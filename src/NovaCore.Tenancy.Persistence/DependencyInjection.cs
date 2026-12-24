using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.Persistence.Audit;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;
using NovaCore.Tenancy.Application.Abstractions.Connectivity;
using NovaCore.Tenancy.Persistence.Connectivity;
using NovaCore.Tenancy.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Tenancy.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddRepositories()
            .AddPersistenceServices()
            .AddUnitOfWork()
            .AddAuditHierarchy();

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
        => builder.AddNpgsql();

    /// <summary>
    /// Registers the context of this service
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        services.AddPostgreSqlDbContext<TenancyDbContext>(connectionString);

        return services;
    }

    /// <summary>
    /// Registers repositories
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
        => services.AddScopedByInterface(
            typeof(IRepository<>),
            typeof(TenancyDbContext));

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
        => services
            .AddScopedByInterface(
                typeof(IPersistenceService),
                typeof(TenancyDbContext))
            .AddScoped<IConnectionTester, ConnectionTester>();

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
        => services.AddScoped<IUnitOfWork, TenancyUnitOfWork>();

    /// <summary>
    /// Declares how audit entries group their entities
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddAuditHierarchy(
        this IServiceCollection services)
    {
        services.ConfigureAuditHierarchy(builder =>
        {
            builder.Entity<Tenant>().IsRoot(x => x.Id);
            builder.Entity<App>().IsRoot(x => x.Id);
            builder
                .Entity<AppTranslation>()
                .BelongsTo<App>(x => x.Id);
            builder
                .Entity<AppResource>()
                .BelongsTo<App>(x => x.OwnerId);
            builder
                .Entity<AppClient>()
                .BelongsTo<App>(x => x.AppId);
            builder
                .Entity<AppClientResource>()
                .BelongsTo<AppClient>(x => x.OwnerId);
            builder.Entity<TenantApp>().IsRoot(x => x.Id);
            builder
                .Entity<TenantAppResource>()
                .BelongsTo<TenantApp>(x => x.OwnerId);
            builder
                .Entity<TenantAppClient>()
                .BelongsTo<TenantApp>(x => x.TenantAppId);
            builder
                .Entity<TenantAppClientResource>()
                .BelongsTo<TenantAppClient>(x => x.OwnerId);
            builder.Entity<ServiceDefinition>().IsRoot(x => x.Id);
            builder
                .Entity<ServiceConnectionTemplate>()
                .BelongsTo<ServiceDefinition>(x => x.ServiceId);
            builder.Entity<TenantConnection>().IsRoot(x => x.Id);
            builder.Entity<TenantSetting>().IsRoot(x => x.Id);
            builder.Entity<Operator>().IsRoot(x => x.Id);
        });

        return services;
    }
}
