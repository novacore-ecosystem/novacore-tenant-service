using NovaCore.Tenancy.Domain.Entities.Bootstrap;

namespace NovaCore.Tenancy.Domain.Entities.Apps;

/// <summary>
/// Bootstrap content of an app client for one language
/// </summary>
public sealed class AppClientResource : ResourceBase
{
    private AppClientResource()
    {
    }

    internal static AppClientResource For(
        Guid ownerId,
        LanguageCode? languageCode)
    {
        var resource = new AppClientResource
        {
            Id = Guid.CreateVersion7(),
        };
        resource.Attach(ownerId, languageCode);

        return resource;
    }
}
