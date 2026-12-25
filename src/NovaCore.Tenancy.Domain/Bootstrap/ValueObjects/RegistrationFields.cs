using System.Text.Json.Serialization;

namespace NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

/// <summary>
/// Rules of the user fields collected around registration
/// </summary>
public sealed class RegistrationFields
{
    /// <summary>Name shown in the interface</summary>
    [JsonPropertyName("displayName")]
    public FieldRule? DisplayName { get; set; }
    /// <summary>Phone number</summary>
    [JsonPropertyName("phone")]
    public FieldRule? Phone { get; set; }
}
