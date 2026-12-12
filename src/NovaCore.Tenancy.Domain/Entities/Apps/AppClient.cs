using NovaCore.Tenancy.Domain.Entities.Clients;

namespace NovaCore.Tenancy.Domain.Entities.Apps;

/// <summary>
/// Client of an app that belongs to no tenant, such as a page of the ecosystem or a root page.
/// </summary>
public sealed class AppClient : ClientBase<AppClientResource>
{
    /// <summary>App the client belongs to.</summary>
    public Guid AppId { get; private set; }

    private AppClient()
    {
    }

    /// <summary>
    /// Issues a client key for an app.
    /// </summary>
    /// <param name="appId">App id</param>
    /// <param name="name">Display name</param>
    /// <param name="expiresAt">End of validity</param>
    /// <returns>The client</returns>
    public static AppClient Create(
        Guid appId,
        string name,
        DateTime? expiresAt = null)
    {
        Guard.NotEmpty(appId, "App id");

        var client = new AppClient
        {
            Id = Guid.CreateVersion7(),
            AppId = appId,
        };
        client.Issue(name, expiresAt);

        return client;
    }

    protected override AppClientResource NewResource(LanguageCode? languageCode)
        => AppClientResource.For(Id, languageCode);
}
