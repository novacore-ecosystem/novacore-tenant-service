using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;
using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Domain.Entities.Operators;

namespace NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

public sealed class LoginHandler(
    IOperatorReadService operatorReadService,
    IOperatorWriteService operatorWriteService,
    IPasswordService passwordService,
    IAccessTokenIssuer tokenIssuer) : ICommandHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(
        LoginCommand request,
        CancellationToken ct = default)
    {
        var username = Operator.NormalizeUsername(request.Username);
        var account = await operatorReadService.FindByUsernameAsync(
            username,
            ct);

        // One message for every failure so callers cannot probe which accounts exist
        if (account is not { IsActive: true })
            throw new UnauthorizedException("Invalid username or password.");

        var isPasswordValid = passwordService.Verify(
            account.PasswordHash,
            request.Password);
        if (!isPasswordValid)
            throw new UnauthorizedException("Invalid username or password.");

        await operatorWriteService.RecordLoginAsync(account.Id, ct);
        var token = tokenIssuer.Issue(account);

        return new LoginResult(token.Value, token.ExpiresAt);
    }
}
