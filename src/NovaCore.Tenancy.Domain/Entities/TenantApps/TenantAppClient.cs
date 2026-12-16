using NovaCore.Tenancy.Domain.Entities.Clients;

namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// Client of an app created by a tenant, such as its admin site or its customer site
/// </summary>
public sealed class TenantAppClient : ClientBase<TenantAppClientResource>
{
    /// <summary>Tenant app the client belongs to</summary>
    public Guid TenantAppId { get; private set; }

    private TenantAppClient()
    {
    }

    /// <summary>
    /// Issues a client key for a tenant app
    /// </summary>
    /// <param name="tenantAppId">Tenant app id</param>
    /// <param name="name">Display name</param>
    /// <param name="expiresAt">End of validity</param>
    /// <returns>The client</returns>
    public static TenantAppClient Create(
        Guid tenantAppId,
        string name,
        DateTime? expiresAt = null)
    {
        Guard.NotEmpty(tenantAppId, "Tenant app id");

        var client = new TenantAppClient
        {
            Id = Guid.CreateVersion7(),
            TenantAppId = tenantAppId,
        };
        client.Issue(name, expiresAt);

        return client;
    }

    protected override TenantAppClientResource NewResource(
        LanguageCode? languageCode)
        => TenantAppClientResource.For(Id, languageCode);
}
