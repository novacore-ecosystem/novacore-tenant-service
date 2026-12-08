using NovaCore.BuildingBlock.Application.Abstractions.Security;

namespace NovaCore.Tenancy.Application.Abstractions.Security;

public interface ITenantSecretProtector : ISecretProtector
{
    /// <summary>
    /// Encrypts a secret for the services that consume it.
    /// </summary>
    /// <param name="plainText">Plain secret</param>
    /// <returns>Cipher text</returns>
    string ProtectForDistribution(string plainText);
}
