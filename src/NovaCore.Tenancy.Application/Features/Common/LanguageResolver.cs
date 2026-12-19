using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Tenancy.Application.Features.Common;

/// <summary>
/// Chooses the language of a read request from the Accept-Language header
/// </summary>
/// <remarks>
/// The first supported tag by quality wins, a regional tag falls back to its primary tag. A missing or unsupported header gives the default language of the owner, then the one of the service.
/// </remarks>
public sealed class LanguageResolver
{
    private const int _maxTags = 20;
    private readonly LanguageCode _default;

    /// <summary>
    /// Creates the resolver
    /// </summary>
    /// <param name="defaultLanguage">Language used when the header gives none</param>
    public LanguageResolver(string defaultLanguage)
    {
        _default = LanguageCode.Create(defaultLanguage);
    }

    /// <summary>
    /// Picks a language
    /// </summary>
    /// <param name="acceptLanguage">Header value, or null</param>
    /// <param name="ownerDefault">Default language set on the app or tenant app; ignored when unsupported</param>
    /// <returns>A supported language</returns>
    public LanguageCode Resolve(
        string? acceptLanguage,
        string? ownerDefault = null)
    {
        var fallback = ownerDefault is not null && LanguageCode.IsValid(ownerDefault)
            ? LanguageCode.Create(ownerDefault)
            : _default;

        if (string.IsNullOrWhiteSpace(acceptLanguage)) return fallback;

        var tags = acceptLanguage
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Take(_maxTags)
            .Select(Parse)
            .Where(x => x.Quality > 0)
            .OrderByDescending(x => x.Quality);

        foreach (var (tag, _) in tags)
        {
            var match = Match(tag);
            if (match is not null) return LanguageCode.Create(match);
        }

        return fallback;
    }

    private static string? Match(string tag)
    {
        var supported = LanguageCodeConstant.SupportedLanguages;
        var exact = supported.FirstOrDefault(x => string.Equals(x, tag, StringComparison.OrdinalIgnoreCase));
        if (exact is not null) return exact;

        var primary = tag.Split('-')[0];
        return supported.FirstOrDefault(x => string.Equals(x, primary, StringComparison.OrdinalIgnoreCase));
    }

    private static (string Tag, double Quality) Parse(string entry)
    {
        var parts = entry.Split(';', 2, StringSplitOptions.TrimEntries);
        var quality = 1d;

        var hasQuality = parts.Length == 2 && parts[1].StartsWith("q=", StringComparison.OrdinalIgnoreCase);
        if (hasQuality && !double.TryParse(
            parts[1][2..],
            System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture,
            out quality))
            quality = 0;

        return (parts[0], quality);
    }
}
