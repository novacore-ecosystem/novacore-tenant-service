namespace NovaCore.Tenancy.Domain.Enums;

/// <summary>
/// Technology a connection string targets.
/// </summary>
public enum DataProvider : byte
{
    /// <summary>PostgreSQL.</summary>
    PostgreSql = 0,
    /// <summary>MongoDB.</summary>
    MongoDb = 1,
    /// <summary>Redis.</summary>
    Redis = 2,
    /// <summary>SQL Server.</summary>
    SqlServer = 3,
    /// <summary>Oracle.</summary>
    Oracle = 4,
    /// <summary>Anything else.</summary>
    Other = 255,
}
