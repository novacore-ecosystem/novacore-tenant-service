using System.Text.RegularExpressions;

namespace NovaCore.Tenancy.Domain.ValueObjects;

/// <summary>
/// Name that distinguishes the connections of one service
/// </summary>
public sealed partial class ConnectionName : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 50;

    private ConnectionName(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static ConnectionName Create(string value)
    {
        var error = GetValidationError(value);
        if (error is not null) throw error;

        return new ConnectionName(Normalize(value));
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
    private static string Normalize(
        string value) => value.Trim().ToLowerInvariant();

    /// <summary>
    /// Finds why a value is not acceptable
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The error, or null when valid</returns>
    private static InvalidArgumentException? GetValidationError(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ExceptionFactory.RequiredField("Connection name cannot be empty.");

        var normalized = Normalize(value);
        if (normalized.Length > MaxLength)
            return ExceptionFactory.ValueTooLarge($"Connection name cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            return ExceptionFactory.InvalidFormat("Connection name must be lowercase, e.g. \"default\" or \"read_only\".");

        return null;
    }

    [GeneratedRegex("^[a-z][a-z0-9]*([_-][a-z0-9]+)*$")]
    private static partial Regex Format();
}
