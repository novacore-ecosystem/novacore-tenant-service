using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.Domain.Common;

/// <summary>
/// Merges a partial JSON object into a stored one
/// </summary>
/// <remarks>
/// Objects merge key by key; any other value, arrays included, is replaced by the patch.
/// </remarks>
public static class JsonMergePatch
{
    /// <summary>
    /// Applies a patch over a stored object
    /// </summary>
    /// <param name="target">Object that is changed</param>
    /// <param name="patch">Partial object to apply</param>
    /// <param name="nullMode">What a null in the patch does</param>
    public static void Apply(
        JsonObject target,
        JsonObject patch,
        NullPatchMode nullMode)
    {
        foreach (var (key, value) in patch)
        {
            if (value is null)
            {
                if (nullMode == NullPatchMode.Remove) target.Remove(key);
                continue;
            }

            if (value is JsonObject patchChild && target[key] is JsonObject targetChild)
            {
                Apply(
                    targetChild,
                    patchChild,
                    nullMode);
                continue;
            }

            target[key] = nullMode == NullPatchMode.Remove
                ? Strip(value)
                : value.DeepClone();
        }
    }

    /// <summary>
    /// Copies a value without the keys whose value is null
    /// </summary>
    /// <param name="value">Value to copy</param>
    /// <returns>The copy</returns>
    private static JsonNode Strip(JsonNode value)
    {
        if (value is not JsonObject source) return value.DeepClone();

        var copy = new JsonObject();
        foreach (var (key, child) in source)
        {
            if (child is not null) copy[key] = Strip(child);
        }

        return copy;
    }
}
