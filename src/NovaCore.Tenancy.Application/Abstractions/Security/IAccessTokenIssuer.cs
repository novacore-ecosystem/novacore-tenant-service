using NovaCore.Tenancy.Domain.Entities.Operators;

namespace NovaCore.Tenancy.Application.Abstractions.Security;

public interface IAccessTokenIssuer
{
    /// <summary>
    /// Issues a token for an operator.
    /// </summary>
    /// <param name="account">Operator</param>
    /// <returns>Token and its expiry</returns>
    AccessToken Issue(Operator account);
}
