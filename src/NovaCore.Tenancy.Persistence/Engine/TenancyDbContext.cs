using NovaCore.BuildingBlock.Persistence.Ef.DbContext;
using NovaCore.BuildingBlock.Persistence.Ef.Inbox;
using NovaCore.BuildingBlock.Persistence.Ef.Outbox;

namespace NovaCore.Tenancy.Persistence.Engine;

public sealed class TenancyDbContext(DbContextOptions<TenancyDbContext> options)
    : DbContextBase(options),
    IOutboxDbContext,
    IInboxDbContext
{
    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<App> Apps { get; set; } = null!;
    public DbSet<AppTranslation> AppTranslations { get; set; } = null!;
    public DbSet<TenantApp> TenantApps { get; set; } = null!;
    public DbSet<TenantAppResource> TenantAppResources { get; set; } = null!;
    public DbSet<ServiceDefinition> Services { get; set; } = null!;
    public DbSet<ServiceConnectionTemplate> ServiceConnectionTemplates { get; set; } = null!;
    public DbSet<TenantConnection> TenantConnections { get; set; } = null!;
    public DbSet<TenantSetting> TenantSettings { get; set; } = null!;
    public DbSet<TenantClient> TenantClients { get; set; } = null!;
    public DbSet<Operator> Operators { get; set; } = null!;
    public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;
    public DbSet<InboxMessage> InboxMessages { get; set; } = null!;
    public DbSet<InboxRetryHistory> InboxRetryHistories { get; set; } = null!;
}
