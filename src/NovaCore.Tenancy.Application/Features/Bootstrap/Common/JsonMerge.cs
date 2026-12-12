using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

/// <summary>
/// Deep merge of JSON objects.
/// </summary>
/// <remarks>
/// Objects merge key by key; any other value, arrays included, is replaced by the upper one.
/// </remarks>
internal static class JsonMerge
{
    /// <summary>
    /// Applies an upper object over a lower one.
    /// </summary>
    /// <param name="lower">Object that is changed</param>
    /// <param name="upper">Object that wins</param>
    internal static void Apply(
        JsonObject lower,
        JsonObject upper)
    {
        foreach (var (key, value) in upper)
        {
            if (value is JsonObject upperChild && lower[key] is JsonObject lowerChild)
            {
                Apply(lowerChild, upperChild);
                continue;
            }

            lower[key] = value?.DeepClone();
        }
    }

    /// <summary>
    /// Parses text that is known to hold an object.
    /// </summary>
    /// <param name="json">JSON text</param>
    /// <returns>The object; empty when the text is not an object</returns>
    internal static JsonObject Parse(string json)
        => JsonNode.Parse(json) as JsonObject ?? [];
}
