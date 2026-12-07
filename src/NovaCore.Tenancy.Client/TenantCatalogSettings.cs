namespace NovaCore.Tenancy.Client;

public sealed class TenantCatalogSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "TenantCatalog";

    /// <summary>gRPC address of the catalog.</summary>
    public string Url { get; set; } = string.Empty;
    /// <summary>Key identifying back-end services.</summary>
    public string ApiKey { get; set; } = string.Empty;
    /// <summary>Base64 key that decrypts distributed secrets.</summary>
    public string DistributionKey { get; set; } = string.Empty;
    /// <summary>Connection this service uses as its database.</summary>
    public string ConnectionName { get; set; } = "default";
}
