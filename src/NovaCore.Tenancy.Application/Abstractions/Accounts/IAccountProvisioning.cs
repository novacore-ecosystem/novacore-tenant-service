using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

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
    /// Invites a system admin of the app
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <param name="email">Email of the admin</param>
    /// <param name="name">Display name</param>
    /// <returns>The id of the new account</returns>
    Task<Guid> CreateAdminAsync(
        Guid tenantId,
        Guid appId,
        string email,
        string name,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the system admins of the app
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <returns>A collection of admins</returns>
    Task<TenantAppAdminDto[]> ListAdminsAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default);

    /// <summary>
    /// Tells whether an email can become a system admin of the app
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <param name="email">Email</param>
    /// <returns>Available, Invited, Admin or Taken</returns>
    Task<string> CheckAdminEmailAsync(
        Guid tenantId,
        Guid appId,
        string email,
        CancellationToken ct = default);
}
