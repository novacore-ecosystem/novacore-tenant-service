namespace NovaCore.Tenancy.Infrastructure.Security.Encryption;

public sealed class EncryptionSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Encryption";

    /// <summary>Id of the key that encrypts new secrets.</summary>
    public string ActiveKeyId { get; set; } = string.Empty;
    /// <summary>Base64 storage keys by id; old ids stay for reading.</summary>
    public Dictionary<string, string> Keys { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Base64 key shared with the services that read tenant configuration.</summary>
    public string DistributionKey { get; set; } = string.Empty;
}
