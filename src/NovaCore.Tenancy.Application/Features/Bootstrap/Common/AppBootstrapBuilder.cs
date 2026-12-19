using System.Text.Json.Nodes;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

/// <summary>
/// Merges the levels of an app into the document a front end reads
/// </summary>
/// <remarks>
/// Levels come from the lowest to the highest and a higher level wins. Inside a level the content of the fallback language is applied first and the requested language over it.
/// </remarks>
public sealed class AppBootstrapBuilder
{
    /// <summary>
    /// Builds the document
    /// </summary>
    /// <param name="layers">Levels from the lowest to the highest</param>
    /// <param name="languageCode">Requested language</param>
    /// <returns>The document</returns>
    public AppBootstrapDto Build(
        BootstrapLayerDto[] layers,
        string? languageCode)
    {
        JsonObject settings = [];
        JsonObject configuration = [];
        JsonObject dictionary = [];

        foreach (var layer in layers)
        {
            JsonMerge.Apply(settings, JsonMerge.Parse(layer.MetadataJson));

            var layerResources = Select(layer, languageCode);
            foreach (var resource in layerResources)
            {
                JsonMerge.Apply(
                    configuration,
                    JsonMerge.Parse(resource.ConfigurationJson));
                JsonMerge.Apply(
                    dictionary,
                    JsonMerge.Parse(resource.DictionaryJson));
            }
        }

        return new AppBootstrapDto(
            BuildVersion(layers),
            languageCode ?? string.Empty,
            settings,
            configuration,
            dictionary);
    }

    /// <summary>
    /// Finds the default language the levels agree on
    /// </summary>
    /// <param name="layers">Levels from the lowest to the highest</param>
    /// <returns>The default language of the highest level that sets one, or null</returns>
    public static string? FindDefaultLanguage(BootstrapLayerDto[] layers)
    {
        string? found = null;

        foreach (var layer in layers)
        {
            var language = JsonMerge.Parse(layer.MetadataJson)["language"]?["defaultLanguage"]?.GetValue<string>();
            if (language is not null) found = language;
        }

        return found;
    }

    /// <summary>
    /// Picks the fallback content, then the content of the language
    /// </summary>
    /// <param name="layer">Level</param>
    /// <param name="languageCode">Requested language</param>
    /// <returns>Content in the order it is applied</returns>
    private static IEnumerable<BootstrapResourceDto> Select(
        BootstrapLayerDto layer,
        string? languageCode)
    {
        var fallback = layer.Resources.FirstOrDefault(x => x.LanguageCode is null);
        if (fallback is not null) yield return fallback;

        if (languageCode is null) yield break;

        var specific = layer.Resources.FirstOrDefault(x => string.Equals(
            x.LanguageCode,
            languageCode,
            StringComparison.OrdinalIgnoreCase));
        if (specific is not null) yield return specific;
    }

    /// <summary>
    /// Joins the revisions of the levels
    /// </summary>
    /// <param name="layers">Levels</param>
    /// <returns>Text that changes when any level changes</returns>
    private static string BuildVersion(BootstrapLayerDto[] layers)
        => string.Join('.', layers.Select(x => x.Revision));
}
