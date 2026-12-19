namespace NovaCore.Tenancy.Domain.Clients.Enums;

/// <summary>
/// Why a client key was revoked
/// </summary>
public enum ClientRevocationReason : byte
{
    /// <summary>An operator revoked it</summary>
    AdminForced = 0,
    /// <summary>The key may be compromised</summary>
    SuspiciousActivity = 1,
    /// <summary>Replaced by a newer key</summary>
    Superseded = 2,
}
