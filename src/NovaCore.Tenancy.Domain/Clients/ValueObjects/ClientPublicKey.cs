using System.Security.Cryptography;

namespace NovaCore.Tenancy.Domain.Clients.ValueObjects;

/// <summary>
/// Random public key that identifies a client
/// </summary>
public sealed class ClientPublicKey : StringValueObject
{
    private const int _entropyBytes = 32;

    /// <summary>Length of the hex representation</summary>
    public const int Length = _entropyBytes * 2;

    private ClientPublicKey(string value) : base(value)
    {
    }

    /// <summary>
    /// Restores an existing key
    /// </summary>
    /// <param name="value">Hex key</param>
    /// <returns>The key</returns>
    public static ClientPublicKey Create(string value)
    {
        if (!IsValid(value))
            throw ExceptionFactory.InvalidFormat($"Client public key must be {Length} hex characters.");

        return new ClientPublicKey(value);
    }

    /// <summary>
    /// Generates a new key
    /// </summary>
    /// <returns>The key</returns>
    public static ClientPublicKey Generate()
        => new(
            Convert.ToHexStringLower(
                RandomNumberGenerator.GetBytes(_entropyBytes)));

    /// <summary>
    /// Whether the value looks like a key
    /// </summary>
    /// <param name="value">Hex key</param>
    /// <returns>True when valid</returns>
    public static bool IsValid(string? value)
        => value is { Length: Length } && value.All(char.IsAsciiHexDigit);
}
