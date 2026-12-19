namespace NovaCore.Tenancy.Domain.Clients.Enums;

/// <summary>
/// State of a client key
/// </summary>
public enum ClientStatus : byte
{
    /// <summary>Usable</summary>
    Active = 0,
    /// <summary>Withdrawn</summary>
    Revoked = 1,
    /// <summary>Past its expiry</summary>
    Expired = 2,
}
