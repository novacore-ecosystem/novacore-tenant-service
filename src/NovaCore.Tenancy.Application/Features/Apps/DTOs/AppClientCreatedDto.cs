namespace NovaCore.Tenancy.Application.Features.Apps.DTOs;

public sealed record AppClientCreatedDto(
    Guid Id,
    string PublicKey);
