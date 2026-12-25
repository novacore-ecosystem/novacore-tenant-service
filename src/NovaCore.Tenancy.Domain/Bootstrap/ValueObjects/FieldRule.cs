using System.Text.Json.Serialization;

namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Whether and when a user field must be provided
/// </summary>
public sealed class FieldRule
{
    /// <summary>Whether the field must be provided</summary>
    [JsonPropertyName("required")]
    public bool? Required { get; set; }
    /// <summary>When the field must be provided</summary>
    [JsonPropertyName("timing")]
    public FieldTiming? Timing { get; set; }
}
