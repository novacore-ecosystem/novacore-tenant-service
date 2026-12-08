using NovaCore.BuildingBlock.MultiTenancy;

namespace NovaCore.Tenancy.Client;

public sealed class TenantSettingReader(TenantDocumentReader reader) : ITenantSettingReader
{
    public async Task<IReadOnlyDictionary<string, string>> GetAsync(
        string tenantKey,
        CancellationToken ct = default)
    {
        var document = await reader.FindByCodeAsync(tenantKey, ct);

        return (document?.Settings ?? []).ToDictionary(
            x => x.Key,
            x => x.IsSecret ? reader.Decrypt(x.Value) : x.Value,
            StringComparer.OrdinalIgnoreCase);
    }
}
