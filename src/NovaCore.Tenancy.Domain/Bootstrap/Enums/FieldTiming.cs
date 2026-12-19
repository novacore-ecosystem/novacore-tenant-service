using System.Text.Json.Serialization;

namespace NovaCore.Tenancy.Domain.Bootstrap.Enums;

/// <summary>
/// When a user field must be provided
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FieldTiming : byte
{
    /// <summary>In the registration request</summary>
    AtRegistration = 0,
    /// <summary>Later; the user detail only raises a flag</summary>
    AfterSignIn = 1,
}
