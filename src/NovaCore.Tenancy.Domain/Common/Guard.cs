using System.Text.Json;

namespace NovaCore.Tenancy.Domain.Common;

/// <summary>
/// Shared argument checks of the domain.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Whether the text is well-formed JSON.
    /// </summary>
    /// <param name="json">JSON text</param>
    /// <returns>True when it can be parsed</returns>
    public static bool IsJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return false;

        try
        {
            using var document = JsonDocument.Parse(json);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>
    /// Throws when the text is not well-formed JSON.
    /// </summary>
    /// <param name="json">JSON text</param>
    /// <param name="label">Field name used in the error</param>
    public static void Json(
        string json,
        string label)
    {
        if (!IsJson(json))
            throw ExceptionFactory.InvalidFormat($"{label} must be well-formed JSON.");
    }

    /// <summary>
    /// Throws when the text is empty.
    /// </summary>
    /// <param name="value">Text</param>
    /// <param name="label">Field name used in the error</param>
    public static void NotEmpty(
        string? value,
        string label)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw ExceptionFactory.RequiredField($"{label} cannot be empty.");
    }

    /// <summary>
    /// Throws when the id is empty.
    /// </summary>
    /// <param name="value">Id</param>
    /// <param name="label">Field name used in the error</param>
    public static void NotEmpty(
        Guid value,
        string label)
    {
        if (value == Guid.Empty)
            throw ExceptionFactory.RequiredField($"{label} cannot be empty.");
    }
}
