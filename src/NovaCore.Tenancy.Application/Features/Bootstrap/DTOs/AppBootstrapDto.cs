using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

public sealed record AppBootstrapDto(
    string Version,
    string Language,
    JsonObject Settings,
    JsonObject Configuration,
    JsonObject Dictionary);
