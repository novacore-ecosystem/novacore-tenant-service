using System.Text.Json.Serialization;

namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Language rules of an app
/// </summary>
public sealed class LanguageSettings
{
    /// <summary>Language used when a read request names none that is supported</summary>
    [JsonPropertyName("defaultLanguage")]
    public string? DefaultLanguage { get; set; }
}
