using System.Text.RegularExpressions;

namespace NovaCore.Tenancy.Domain.TenantSettings.ValueObjects;

/// <summary>
/// Key of a tenant setting; colons separate sections
/// </summary>
public sealed partial class SettingKey : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 200;

    private SettingKey(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static SettingKey Create(string value)
    {
        var error = GetValidationError(value);
        if (error is not null) throw error;

        return new SettingKey(Normalize(value));
    }

    /// <summary>
    /// Whether the value is acceptable
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>True when valid</returns>
    public static bool IsValid(
        string? value) => GetValidationError(value) is null;

    /// <summary>
    /// Normalizes a raw value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>Normalized value</returns>
    private static string Normalize(string value) => value.Trim();

    /// <summary>
    /// Finds why a value is not acceptable
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The error, or null when valid</returns>
    private static InvalidArgumentException? GetValidationError(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ExceptionFactory.RequiredField("Setting key cannot be empty.");

        var normalized = Normalize(value);
        if (normalized.Length > MaxLength)
            return ExceptionFactory.ValueTooLarge($"Setting key cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            return ExceptionFactory.InvalidFormat("Setting key is not valid, e.g. \"Mail:Sender\".");

        return null;
    }

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_.-]*(:[A-Za-z0-9_.-]+)*$")]
    private static partial Regex Format();
}
