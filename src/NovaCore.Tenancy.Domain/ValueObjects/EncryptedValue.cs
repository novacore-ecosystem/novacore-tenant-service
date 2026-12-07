namespace NovaCore.Tenancy.Domain.ValueObjects;

/// <summary>
/// Cipher text of a secret; the domain never holds the plain value.
/// </summary>
public sealed class EncryptedValue : StringValueObject
{
    private EncryptedValue(string value) : base(value)
    {
    }

    /// <summary>
    /// Wraps cipher text.
    /// </summary>
    /// <param name="cipherText">Cipher text</param>
    /// <returns>The encrypted value</returns>
    public static EncryptedValue Create(string cipherText)
    {
        Guard.NotEmpty(cipherText, "Encrypted value");

        return new EncryptedValue(cipherText);
    }

    /// <summary>
    /// Hides the content from logs.
    /// </summary>
    /// <returns>A fixed mask</returns>
    public override string ToString() => "***";
}
