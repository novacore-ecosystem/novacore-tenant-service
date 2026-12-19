namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

public enum ClientSettingsScopeKind
{
    /// <summary>Every client</summary>
    All,
    /// <summary>Clients of an app, with or without a tenant</summary>
    App,
    /// <summary>Clients a tenant created for one of its apps</summary>
    TenantApp,
    /// <summary>One client without a tenant</summary>
    AppClient,
    /// <summary>One client created by a tenant</summary>
    TenantAppClient,
}

public sealed record ClientSettingsScope(
    ClientSettingsScopeKind Kind,
    Guid Id)
{
    public static ClientSettingsScope All { get; } = new(
        ClientSettingsScopeKind.All,
        Guid.Empty);
}
