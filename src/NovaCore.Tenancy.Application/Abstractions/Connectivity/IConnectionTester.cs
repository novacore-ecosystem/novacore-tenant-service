using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Application.Abstractions.Connectivity;

public interface IConnectionTester
{
    /// <summary>
    /// Tries to open a connection to the target
    /// </summary>
    /// <param name="provider">Data provider</param>
    /// <param name="connectionString">Plain connection string</param>
    /// <returns>Outcome with a short reason when it failed</returns>
    Task<ConnectionTestResult> TestAsync(
        DataProvider provider,
        string connectionString,
        CancellationToken ct = default);
}

public sealed record ConnectionTestResult(
    bool Succeeded,
    string? Error);
