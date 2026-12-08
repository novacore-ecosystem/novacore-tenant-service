using Microsoft.Extensions.Options;

using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Tenancy.Infrastructure.Security.Encryption;

/// <summary>
/// Encrypts secrets with rotatable storage keys and a separate distribution key.
/// </summary>
/// <remarks>
/// Stored form is the key id, a dot, then the cipher text.
/// </remarks>
public sealed class SecretProtector(IOptions<EncryptionSettings> options) : ISecretProtector
{
    private const char _separator = '.';

    private readonly EncryptionSettings _settings = options.Value;

    public string Protect(string plainText)
        => $"{_settings.ActiveKeyId}{_separator}{SecretCipher.Encrypt(plainText, GetKey(_settings.ActiveKeyId))}";

    public string Unprotect(string cipherText)
    {
        var index = cipherText.IndexOf(_separator);
        if (index <= 0)
            throw new InvalidOperationException("Stored secret has no key id.");

        return SecretCipher.Decrypt(cipherText[(index + 1)..], GetKey(cipherText[..index]));
    }

    public string ProtectForDistribution(string plainText)
        => SecretCipher.Encrypt(plainText, SecretCipher.ParseKey(_settings.DistributionKey));

    /// <summary>
    /// Gets a storage key.
    /// </summary>
    /// <param name="keyId">Key id</param>
    /// <returns>Key bytes</returns>
    private byte[] GetKey(string keyId)
        => SecretCipher.ParseKey(_settings.Keys.GetValueOrDefault(keyId));
}
