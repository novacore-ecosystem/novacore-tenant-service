namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

public sealed record SetAppResourceCommand(
    Guid Id,
    string? Language,
    string? ConfigurationJson,
    string? DictionaryJson) : ICommand;
