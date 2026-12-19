namespace NovaCore.Tenancy.Application.Features.Common;

public sealed record ResourceDto(
    string Language,
    string ConfigurationJson,
    string DictionaryJson,
    string BaseConfigurationJson,
    string BaseDictionaryJson);
