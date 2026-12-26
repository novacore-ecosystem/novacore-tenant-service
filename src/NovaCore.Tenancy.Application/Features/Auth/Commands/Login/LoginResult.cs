using NovaCore.BuildingBlock.SharedKernel.Security;

namespace NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

public sealed record LoginResult(
    [Sensitive(visibleTail: 4)] string AccessToken,
    DateTime ExpiresAt);
