using NovaCore.Tenancy.Domain.Entities.Bootstrap;

namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// Bootstrap content of a tenant app client for one language
/// </summary>
public sealed class TenantAppClientResource : ResourceBase
{
    private TenantAppClientResource()
    {
    }

    internal static TenantAppClientResource For(
        Guid ownerId,
        LanguageCode? languageCode)
    {
        var resource = new TenantAppClientResource
        {
            Id = Guid.CreateVersion7(),
        };
        resource.Attach(ownerId, languageCode);

        return resource;
    }
}
