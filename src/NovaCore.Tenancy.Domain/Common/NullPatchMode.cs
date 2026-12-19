namespace NovaCore.Tenancy.Domain.Common;

/// <summary>
/// What a null in a patch does to the stored value
/// </summary>
public enum NullPatchMode
{
    /// <summary>The stored value stays</summary>
    Keep = 1,
    /// <summary>The stored key is removed</summary>
    Remove = 2,
}
