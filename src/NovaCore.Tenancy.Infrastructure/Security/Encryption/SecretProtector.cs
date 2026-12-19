using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;
using NovaCore.Tenancy.Application.Abstractions.Security;

namespace NovaCore.Tenancy.Infrastructure.Security.Encryption;

/// <summary>
/// Adds the key shared with consumers to the storage key ring
/// </summary>
public sealed class SecretProtector(IOptions<EncryptionSettings> options)
    : KeyRingSecretProtector(options.Value), ITenantSecretProtector
{
    private readonly byte[] _distributionKey = SecretCipher.ParseKey(
        options.Value.DistributionKey);

    public string ProtectForDistribution(string plainText)
        => SecretCipher.Encrypt(plainText, _distributionKey);
}
