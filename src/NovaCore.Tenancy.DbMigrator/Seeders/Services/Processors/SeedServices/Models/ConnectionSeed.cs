using System.Text.Json.Serialization;

using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices.Models;

public sealed class ConnectionSeed
{
    /// <summary>Connection name</summary>
    public string Name { get; set; } = "default";
    /// <summary>Target technology</summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DataProvider Provider { get; set; }
    /// <summary>Plain template with placeholders</summary>
    public string Template { get; set; } = string.Empty;
}
