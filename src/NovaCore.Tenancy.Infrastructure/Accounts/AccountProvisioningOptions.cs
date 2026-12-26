namespace NovaCore.Tenancy.Infrastructure.Accounts;

public sealed class AccountProvisioningOptions
{
    /// <summary>Address of the gRPC endpoint of the account service</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Key the account service expects from other services</summary>
    public string ServiceKey { get; set; } = string.Empty;
}
