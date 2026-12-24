namespace NovaCore.Tenancy.Domain.Common;

/// <summary>
/// Outcome of the last connection test
/// </summary>
public enum ConnectionCheckStatus : byte
{
    /// <summary>The target accepted the connection</summary>
    Succeeded = 1,
    /// <summary>The target could not be reached or refused the connection</summary>
    Failed = 2,
}
