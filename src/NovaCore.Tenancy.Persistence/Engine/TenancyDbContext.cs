using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.Tenancy.Persistence.Engine;

public sealed class TenancyDbContext(DbContextOptions<TenancyDbContext> options)
    : DbContextBase(options)
{
    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<App> Apps { get; set; } = null!;
    public DbSet<AppTranslation> AppTranslations { get; set; } = null!;
    public DbSet<TenantApp> TenantApps { get; set; } = null!;
    public DbSet<AppResource> AppResources { get; set; } = null!;
    public DbSet<AppClientResource> AppClientResources { get; set; } = null!;
    public DbSet<TenantAppResource> TenantAppResources { get; set; } = null!;
    public DbSet<TenantAppClientResource> TenantAppClientResources { get; set; } = null!;
    public DbSet<ServiceDefinition> Services { get; set; } = null!;
    public DbSet<ServiceConnectionTemplate> ServiceConnectionTemplates { get; set; } = null!;
    public DbSet<TenantConnection> TenantConnections { get; set; } = null!;
    public DbSet<TenantSetting> TenantSettings { get; set; } = null!;
    public DbSet<AppClient> AppClients { get; set; } = null!;
    public DbSet<TenantAppClient> TenantAppClients { get; set; } = null!;
    public DbSet<Operator> Operators { get; set; } = null!;
}
