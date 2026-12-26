using System.Data.Common;

using NovaCore.BuildingBlock.SharedKernel.Security;
using NovaCore.BuildingBlock.SharedKernel.Text;

namespace NovaCore.Tenancy.Application.Features.Tenants.Common;

/// <summary>
/// Connection string split into editable parts, password masked
/// </summary>
public sealed record ConnectionPartsDto(
    string? Host,
    int? Port,
    string? Database,
    string? Username,
    string? MaskedPassword,
    Dictionary<string, string> Options);

/// <summary>
/// Parts sent by a caller; a missing password keeps the stored one
/// </summary>
public sealed record ConnectionPartsInput(
    string? Host,
    int? Port,
    string? Database,
    string? Username,
    [Sensitive] string? Password,
    Dictionary<string, string>? Options);

/// <summary>
/// Splits a connection string into parts and joins parts back
/// </summary>
public static class ConnectionParts
{
    private static readonly string[] _hostKeys = ["Host", "Server"];
    private static readonly string[] _portKeys = ["Port"];
    private static readonly string[] _databaseKeys = ["Database", "Initial Catalog"];
    private static readonly string[] _usernameKeys = ["Username", "User Id", "User", "UID"];
    private static readonly string[] _passwordKeys = ["Password", "PWD"];

    /// <summary>
    /// Splits a connection string; null when it cannot be parsed
    /// </summary>
    /// <param name="connectionString">Plain connection string</param>
    /// <returns>The parts with a masked password</returns>
    public static ConnectionPartsDto? Read(string connectionString)
    {
        var builder = TryParse(connectionString);
        if (builder is null) return null;

        var port = int.TryParse(Find(builder, _portKeys), out var parsedPort)
            ? parsedPort
            : (int?)null;
        var password = Find(builder, _passwordKeys);
        var known = _hostKeys
            .Concat(_portKeys)
            .Concat(_databaseKeys)
            .Concat(_usernameKeys)
            .Concat(_passwordKeys)
            .ToArray();
        var options = builder.Keys
            .Cast<string>()
            .Where(k => !known.Contains(k, StringComparer.OrdinalIgnoreCase))
            .ToDictionary(
                k => k,
                k => builder[k]?.ToString() ?? string.Empty);

        return new ConnectionPartsDto(
            Find(builder, _hostKeys),
            port,
            Find(builder, _databaseKeys),
            Find(builder, _usernameKeys),
            password is null ? null : SecretMask.Mask(password),
            options);
    }

    /// <summary>
    /// Joins parts into a connection string, taking the password from the stored one when none is given
    /// </summary>
    /// <param name="input">Parts from the caller</param>
    /// <param name="existing">Stored connection string, if any</param>
    /// <returns>The connection string</returns>
    public static string Build(
        ConnectionPartsInput input,
        string? existing)
    {
        var stored = existing is null ? null : TryParse(existing);
        var builder = new DbConnectionStringBuilder();

        foreach (var (key, value) in input.Options ?? [])
            builder[key] = value;

        Set(builder, _hostKeys, "Host", input.Host);
        Set(builder, _portKeys, "Port", input.Port?.ToString());
        Set(builder, _databaseKeys, "Database", input.Database);
        Set(builder, _usernameKeys, "Username", input.Username);

        var password = string.IsNullOrEmpty(input.Password)
            ? stored is null ? null : Find(stored, _passwordKeys)
            : input.Password;
        Set(builder, _passwordKeys, "Password", password);

        return builder.ConnectionString;
    }

    private static DbConnectionStringBuilder? TryParse(string connectionString)
    {
        try
        {
            return new DbConnectionStringBuilder { ConnectionString = connectionString };
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static string? Find(
        DbConnectionStringBuilder builder,
        string[] keys)
    {
        foreach (var key in keys)
        {
            if (builder.TryGetValue(key, out var value))
                return value?.ToString();
        }

        return null;
    }

    private static void Set(
        DbConnectionStringBuilder builder,
        string[] synonyms,
        string key,
        string? value)
    {
        foreach (var name in synonyms)
            builder.Remove(name);

        if (!string.IsNullOrWhiteSpace(value))
            builder[key] = value;
    }
}
