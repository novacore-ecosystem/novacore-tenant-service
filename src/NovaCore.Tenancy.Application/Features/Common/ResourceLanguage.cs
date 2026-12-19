namespace NovaCore.Tenancy.Application.Features.Common;

/// <summary>
/// Names the content that belongs to no language when a language is part of a path
/// </summary>
public static class ResourceLanguage
{
    /// <summary>Path value that targets the content shared by every language</summary>
    public const string Base = "base";

    /// <summary>
    /// Turns a path value into a language
    /// </summary>
    /// <param name="value">Path value</param>
    /// <returns>Null for the shared content, otherwise the value</returns>
    public static string? FromRoute(string value)
        => string.Equals(value, Base, StringComparison.OrdinalIgnoreCase) ? null : value;
}
