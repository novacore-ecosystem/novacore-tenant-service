using NovaCore.Tenancy.Domain.Entities.Operators;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;

public interface IOperatorReadService
{
    /// <summary>
    /// Finds an operator by sign-in name.
    /// </summary>
    /// <param name="username">Normalized sign-in name</param>
    /// <returns>The operator, or null</returns>
    Task<Operator?> FindByUsernameAsync(
        string username,
        CancellationToken ct = default);
}
