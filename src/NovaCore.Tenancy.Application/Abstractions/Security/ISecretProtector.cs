namespace NovaCore.Tenancy.Application.Abstractions.Security;

public interface ISecretProtector
{
    /// <summary>
    /// Encrypts a secret for storage.
    /// </summary>
    /// <param name="plainText">Plain secret</param>
    /// <returns>Cipher text</returns>
    string Protect(string plainText);

    /// <summary>
    /// Decrypts a stored secret.
    /// </summary>
    /// <param name="cipherText">Cipher text</param>
    /// <returns>Plain secret</returns>
    string Unprotect(string cipherText);

    /// <summary>
    /// Encrypts a secret for the services that consume it.
    /// </summary>
    /// <param name="plainText">Plain secret</param>
    /// <returns>Cipher text</returns>
    string ProtectForDistribution(string plainText);
}
