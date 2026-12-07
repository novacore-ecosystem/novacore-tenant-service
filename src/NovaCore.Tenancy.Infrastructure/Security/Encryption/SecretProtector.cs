using Microsoft.Extensions.Options;

using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Contracts.Security;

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

    /// <summary>
    /// Encrypts a secret for storage.
    /// </summary>
    /// <param name="plainText">Plain secret</param>
    /// <returns>Cipher text with its key id</returns>
    public string Protect(string plainText)
        => $"{_settings.ActiveKeyId}{_separator}{SecretCipher.Encrypt(plainText, GetKey(_settings.ActiveKeyId))}";

    /// <summary>
    /// Decrypts a stored secret.
    /// </summary>
    /// <param name="cipherText">Cipher text with its key id</param>
    /// <returns>Plain secret</returns>
    public string Unprotect(string cipherText)
    {
        var index = cipherText.IndexOf(_separator);
        if (index <= 0)
            throw new InvalidOperationException("Stored secret has no key id.");

        return SecretCipher.Decrypt(cipherText[(index + 1)..], GetKey(cipherText[..index]));
    }

    /// <summary>
    /// Encrypts a secret for consumers.
    /// </summary>
    /// <param name="plainText">Plain secret</param>
    /// <returns>Cipher text</returns>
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
