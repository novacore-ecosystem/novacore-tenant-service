using System.Security.Cryptography;
using System.Text;

namespace NovaCore.Tenancy.Contracts.Security;

// TEMP-BB: move to NovaCore.BuildingBlock.Infrastructure (Security)
/// <summary>
/// AES-256-GCM encryption of short secrets.
/// </summary>
/// <remarks>
/// Output is base64 of nonce, tag and cipher text.
/// </remarks>
public static class SecretCipher
{
    /// <summary>Required key length in bytes.</summary>
    public const int KeySize = 32;

    private const int _nonceSize = 12;
    private const int _tagSize = 16;

    /// <summary>
    /// Encrypts a text.
    /// </summary>
    /// <param name="plainText">Plain text</param>
    /// <param name="key">256-bit key</param>
    /// <returns>Base64 cipher text</returns>
    public static string Encrypt(
        string plainText,
        byte[] key)
    {
        var plain = Encoding.UTF8.GetBytes(plainText);
        var output = new byte[_nonceSize + _tagSize + plain.Length];
        var nonce = output.AsSpan(0, _nonceSize);
        var tag = output.AsSpan(_nonceSize, _tagSize);
        var cipher = output.AsSpan(_nonceSize + _tagSize);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(key, _tagSize);
        aes.Encrypt(
            nonce,
            plain,
            cipher,
            tag);

        return Convert.ToBase64String(output);
    }

    /// <summary>
    /// Decrypts a text.
    /// </summary>
    /// <param name="cipherText">Base64 cipher text</param>
    /// <param name="key">256-bit key</param>
    /// <returns>Plain text</returns>
    public static string Decrypt(
        string cipherText,
        byte[] key)
    {
        var input = Convert.FromBase64String(cipherText);
        var plain = new byte[input.Length - _nonceSize - _tagSize];

        using var aes = new AesGcm(key, _tagSize);
        aes.Decrypt(
            input.AsSpan(0, _nonceSize),
            input.AsSpan(_nonceSize + _tagSize),
            input.AsSpan(_nonceSize, _tagSize),
            plain);

        return Encoding.UTF8.GetString(plain);
    }

    /// <summary>
    /// Reads a base64 key.
    /// </summary>
    /// <param name="base64Key">Base64 key</param>
    /// <returns>Key bytes</returns>
    public static byte[] ParseKey(string? base64Key)
    {
        if (string.IsNullOrWhiteSpace(base64Key))
            throw new InvalidOperationException("Encryption key is not configured.");

        var key = Convert.FromBase64String(base64Key);

        return key.Length == KeySize
            ? key
            : throw new InvalidOperationException($"Encryption key must be {KeySize} bytes.");
    }
}
