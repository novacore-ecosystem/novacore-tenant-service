using System.Text.Json.Nodes;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Domain.TenantApps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

public interface ITenantAppWriteService
{
    /// <summary>
    /// Stages a new grant
    /// </summary>
    /// <param name="tenantApp">Grant entity</param>
    Task AddAsync(
        TenantApp tenantApp,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a new state and end of access of a grant
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="status">Requested state</param>
    /// <param name="expiresAt">End of access</param>
    Task SetStatusAsync(
        Guid id,
        TenantAppStatus status,
        DateTime? expiresAt,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a new note for a grant
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="note">Note text, blank clears it</param>
    Task SetNoteAsync(
        Guid id,
        string? note,
        CancellationToken ct = default);

    /// <summary>
    /// Stages new content of a language; a part left null is kept
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="language">Language; null is the fallback</param>
    /// <param name="configurationJson">New configuration</param>
    /// <param name="dictionaryJson">New dictionary</param>
    Task SetResourceAsync(
        Guid id,
        LanguageCode? language,
        string? configurationJson,
        string? dictionaryJson,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a change of the given registration properties
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="patch">Registration settings holding only the properties to change</param>
    Task PatchRegistrationAsync(
        Guid id,
        RegistrationSettings patch,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the registration group
    /// </summary>
    /// <param name="id">Grant id</param>
    Task ResetRegistrationAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a change of the given language properties
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="patch">Language settings holding only the properties to change</param>
    Task PatchLanguageAsync(
        Guid id,
        LanguageSettings patch,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the language group
    /// </summary>
    /// <param name="id">Grant id</param>
    Task ResetLanguageAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a merge of partial content into a language
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="language">Language; null is the fallback</param>
    /// <param name="configuration">Partial configuration; null leaves it as it is</param>
    /// <param name="dictionary">Partial dictionary; null leaves it as it is</param>
    Task MergeResourceAsync(
        Guid id,
        LanguageCode? language,
        JsonObject? configuration,
        JsonObject? dictionary,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a permission scope change
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="grant">Keys to add</param>
    /// <param name="revoke">Keys to remove</param>
    /// <returns>The changed grant</returns>
    Task<TenantApp> ChangePermissionScopeAsync(
        Guid id,
        IEnumerable<string> grant,
        IEnumerable<string> revoke,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a switch of the permission boundary
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="enabled">Is enabled</param>
    /// <returns>The changed grant</returns>
    Task<TenantApp> SetPermissionBoundaryAsync(
        Guid id,
        bool enabled,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the content of a language
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="language">Language; null is the fallback</param>
    Task RemoveResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default);
}
