namespace NovaCore.Tenancy.Application.Abstractions.Accounts;

/// <summary>
/// Prepares the accounts of a tenant app in the account service
/// </summary>
public interface IAccountProvisioning
{
    /// <summary>
    /// Gives the app its static roles
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <returns>A task that ends when the roles exist</returns>
    Task SeedAppRolesAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default);

    /// <summary>
    /// Creates the first system-admin account of the app
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <param name="email">Email of the admin</param>
    /// <param name="name">Display name</param>
    /// <returns>The id of the new account</returns>
    Task<Guid> CreateFirstAdminAsync(
        Guid tenantId,
        Guid appId,
        string email,
        string name,
        CancellationToken ct = default);
}
