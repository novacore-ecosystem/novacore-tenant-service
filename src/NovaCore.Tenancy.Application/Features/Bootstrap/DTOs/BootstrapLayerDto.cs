namespace NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

public sealed record BootstrapLayerDto(
    int Revision,
    string MetadataJson,
    BootstrapResourceDto[] Resources,
    Guid OwnerId = default);

public sealed record BootstrapResourceDto(
    string? LanguageCode,
    string ConfigurationJson,
    string DictionaryJson);
