namespace NovaCore.Tenancy.Client;

public sealed class TenantSettingReader(TenantDocumentReader reader) : ITenantSettingReader
{
    public async Task<IReadOnlyDictionary<string, string>> GetAsync(
        string tenantCode,
        CancellationToken ct = default)
    {
        var document = await reader.FindByCodeAsync(tenantCode, ct);

        return (document?.Settings ?? []).ToDictionary(
            x => x.Key,
            x => x.IsSecret ? reader.Decrypt(x.Value) : x.Value,
            StringComparer.OrdinalIgnoreCase);
    }
}
