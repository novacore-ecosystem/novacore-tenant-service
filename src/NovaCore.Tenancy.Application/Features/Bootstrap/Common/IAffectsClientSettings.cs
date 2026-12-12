namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

/// <summary>
/// Marks a request whose success changes the settings that clients read.
/// </summary>
public interface IAffectsClientSettings
{
    /// <summary>Clients whose cached settings are stale after the request.</summary>
    ClientSettingsScope Scope { get; }
}
