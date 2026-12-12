namespace NovaCore.Tenancy.Domain.Settings;

/// <summary>
/// Whether and when a user field must be provided.
/// </summary>
public sealed class FieldRule
{
    /// <summary>Whether the field must be provided.</summary>
    public bool? Required { get; set; }
    /// <summary>When the field must be provided.</summary>
    public FieldTiming? Timing { get; set; }
}
