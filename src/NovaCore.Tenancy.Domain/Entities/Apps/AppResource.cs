using NovaCore.Tenancy.Domain.Entities.Bootstrap;

namespace NovaCore.Tenancy.Domain.Entities.Apps;

/// <summary>
/// Default bootstrap content of an app for one language
/// </summary>
public sealed class AppResource : ResourceBase
{
    private AppResource()
    {
    }

    internal static AppResource For(
        Guid ownerId,
        LanguageCode? languageCode)
    {
        var resource = new AppResource
        {
            Id = Guid.CreateVersion7(),
        };
        resource.Attach(ownerId, languageCode);

        return resource;
    }
}
