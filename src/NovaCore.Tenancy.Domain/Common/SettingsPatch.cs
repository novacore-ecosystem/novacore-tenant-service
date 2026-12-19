using System.Text.Json;
using System.Text.Json.Nodes;
using NovaCore.BuildingBlock.SharedKernel.Serialization;

namespace NovaCore.Tenancy.Domain.Common;

/// <summary>
/// Applies a partial change to a typed group of settings
/// </summary>
/// <remarks>
/// A property left null in the patch keeps its stored value, at any depth.
/// </remarks>
public static class SettingsPatch
{
    /// <summary>
    /// Merges the given properties into the stored group
    /// </summary>
    /// <param name="current">Stored group; null when never set</param>
    /// <param name="patch">Group holding only the properties to change</param>
    /// <typeparam name="T">Group type</typeparam>
    /// <returns>The merged group</returns>
    public static T Merge<T>(
        T? current,
        T patch) where T : class
    {
        var target = ToObject(current);
        var source = ToObject(patch);

        JsonMergePatch.Apply(
            target,
            source,
            NullPatchMode.Keep);

        return target.Deserialize<T>(JsonSerializerConfiguration.Default)!;
    }

    /// <summary>
    /// Converts a group to a JSON object
    /// </summary>
    /// <param name="group">Group to convert</param>
    /// <returns>The object; empty for null</returns>
    private static JsonObject ToObject<T>(T? group) where T : class
        => group is null
            ? []
            : JsonSerializer.SerializeToNode(
                group,
                JsonSerializerConfiguration.Default) as JsonObject ?? [];
}
