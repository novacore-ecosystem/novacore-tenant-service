using System.Text.Json.Nodes;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

public sealed record AppBootstrapDto(
    string Version,
    JsonObject Settings,
    JsonObject Configuration,
    JsonObject Dictionary);
