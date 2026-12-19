using System.Text.Json.Nodes;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Domain.Apps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

public interface IAppWriteService
{
    /// <summary>
    /// Stages a new app
    /// </summary>
    /// <param name="app">App entity</param>
    Task AddAsync(
        App app,
        CancellationToken ct = default);

    /// <summary>
    /// Stages new details and the active flag of an app
    /// </summary>
    /// <param name="id">App id</param>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="isActive">Is active</param>
    Task UpdateDetailsAsync(
        Guid id,
        string name,
        string? description,
        bool isActive,
        CancellationToken ct = default);

    /// <summary>
    /// Stages new content of a language; a part left null is kept
    /// </summary>
    /// <param name="id">App id</param>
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
    /// <param name="id">App id</param>
    /// <param name="patch">Registration settings holding only the properties to change</param>
    Task PatchRegistrationAsync(
        Guid id,
        RegistrationSettings patch,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the registration group
    /// </summary>
    /// <param name="id">App id</param>
    Task ResetRegistrationAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a change of the given language properties
    /// </summary>
    /// <param name="id">App id</param>
    /// <param name="patch">Language settings holding only the properties to change</param>
    Task PatchLanguageAsync(
        Guid id,
        LanguageSettings patch,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the language group
    /// </summary>
    /// <param name="id">App id</param>
    Task ResetLanguageAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a merge of partial content into a language
    /// </summary>
    /// <param name="id">App id</param>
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
    /// Stages the removal of the content of a language
    /// </summary>
    /// <param name="id">App id</param>
    /// <param name="language">Language; null is the fallback</param>
    Task RemoveResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default);
}
