using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;

namespace NovaCore.Tenancy.Infrastructure.Security.Encryption;

public sealed class EncryptionSettings : KeyRingSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Encryption";

    /// <summary>Base64 key shared with the services that read tenant configuration.</summary>
    public string DistributionKey { get; set; } = string.Empty;
}
