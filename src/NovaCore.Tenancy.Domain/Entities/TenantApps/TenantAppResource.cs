using NovaCore.Tenancy.Domain.Entities.Bootstrap;

namespace NovaCore.Tenancy.Domain.Entities.TenantApps;

/// <summary>
/// Bootstrap content of a tenant app for one language
/// </summary>
public sealed class TenantAppResource : ResourceBase
{
    private TenantAppResource()
    {
    }

    internal static TenantAppResource For(
        Guid ownerId,
        LanguageCode? languageCode)
    {
        var resource = new TenantAppResource
        {
            Id = Guid.CreateVersion7(),
        };
        resource.Attach(ownerId, languageCode);

        return resource;
    }
}
