using NovaCore.Tenancy.Domain.Entities.Apps;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

public interface IAppWriteService
{
    /// <summary>
    /// Stages a new app.
    /// </summary>
    /// <param name="app">App entity</param>
    Task AddAsync(
        App app,
        CancellationToken ct = default);

    /// <summary>
    /// Loads an app with its content, applies a change and stages it.
    /// </summary>
    /// <param name="id">App id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<App> change,
        CancellationToken ct = default);
}
