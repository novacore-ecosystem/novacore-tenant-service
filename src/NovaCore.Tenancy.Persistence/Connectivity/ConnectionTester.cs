using Npgsql;

using NovaCore.Tenancy.Application.Abstractions.Connectivity;
using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Persistence.Connectivity;

public sealed class ConnectionTester : IConnectionTester
{
    private const int _maxErrorLength = 500;
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(5);

    public async Task<ConnectionTestResult> TestAsync(
        DataProvider provider,
        string connectionString,
        CancellationToken ct = default)
    {
        if (provider != DataProvider.PostgreSql)
            return new(false, $"Provider {provider} cannot be tested yet.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(_timeout);

        try
        {
            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(timeout.Token);
            await using var command = new NpgsqlCommand("SELECT 1", connection);
            await command.ExecuteScalarAsync(timeout.Token);
            return new(true, null);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return new(false, Describe(exception));
        }
    }

    private static string Describe(Exception exception)
    {
        var text = exception is OperationCanceledException
            ? "Timed out."
            : exception.Message;

        return text.Length <= _maxErrorLength
            ? text
            : text[.._maxErrorLength];
    }
}
