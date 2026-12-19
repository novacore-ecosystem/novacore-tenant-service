using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;
using NovaCore.Tenancy.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Auth.Commands.Login;

public sealed class LoginHandlerTests
{
    [Fact]
    public async Task Handle_UnknownUsername_Throws()
    {
        var handler = new LoginHandler(
            Substitute.For<IOperatorReadService>(),
            Substitute.For<IOperatorWriteService>(),
            Substitute.For<IPasswordService>(),
            Substitute.For<IAccessTokenIssuer>());

        await Should.ThrowAsync<UnauthorizedException>(
            () => handler.Handle(
                new LoginCommand("nobody", "secret"),
                CancellationToken.None));
    }
}
