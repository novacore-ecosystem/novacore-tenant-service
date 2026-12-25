using System.Text.RegularExpressions;

namespace NovaCore.Tenancy.Domain.Services.ValueObjects;

/// <summary>
/// Stable lowercase identifier of a back-end service, e.g. chat-service
/// </summary>
public sealed partial class ServiceCode : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 100;

    private ServiceCode(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static ServiceCode Create(string value)
    {
        var error = GetValidationError(value);
        if (error is not null) throw error;

        return new ServiceCode(Normalize(value));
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
            return ExceptionFactory.RequiredField("Service code cannot be empty.");

        var normalized = Normalize(value);
        if (normalized.Length > MaxLength)
            return ExceptionFactory.ValueTooLarge($"Service code cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            return ExceptionFactory.InvalidFormat("Service code must be lowercase letters and digits separated by - or _, e.g. \"chat-service\".");

        return null;
    }

    [GeneratedRegex("^[a-z][a-z0-9]*([_-][a-z0-9]+)*$")]
    private static partial Regex Format();
}
