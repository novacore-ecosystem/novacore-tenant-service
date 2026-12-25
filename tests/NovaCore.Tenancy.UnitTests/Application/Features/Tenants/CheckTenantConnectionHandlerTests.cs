using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Connectivity;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class CheckTenantConnectionHandlerTests
{
    private readonly ITenantConnectionReadService _readService = Substitute.For<ITenantConnectionReadService>();
    private readonly ITenantConnectionWriteService _writeService = Substitute.For<ITenantConnectionWriteService>();
    private readonly ISecretProtector _protector = Substitute.For<ISecretProtector>();
    private readonly IConnectionTester _tester = Substitute.For<IConnectionTester>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CheckTenantConnectionHandler _handler;
    private readonly CheckTenantConnectionCommand _command = new(Guid.CreateVersion7(), "accounts", "default");

    public CheckTenantConnectionHandlerTests()
    {
        _protector.Unprotect("cipher").Returns("Host=db");
        _unitOfWork
            .ExecuteTransactionAsync(Arg.Any<Func<Task>>(), Arg.Any<Func<Task>?>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0).Invoke();
                return true;
            });
        _handler = new CheckTenantConnectionHandler(
            _readService,
            _writeService,
            _protector,
            _tester,
            _unitOfWork,
            TimeProvider.System);
    }

    private void GivenConnection() => _readService
        .FindTargetAsync(
            _command.TenantId,
            Arg.Any<ServiceCode>(),
            Arg.Any<ConnectionName>(),
            Arg.Any<CancellationToken>())
        .Returns(new TenantConnectionTarget(Guid.CreateVersion7(), DataProvider.PostgreSql, "cipher"));

    [Fact]
    public async Task Handle_UnknownConnection_ThrowsNotFound()
    {
        await Should.ThrowAsync<NotFoundException>(() => _handler.Handle(_command));
    }

    [Fact]
    public async Task Handle_ReachableTarget_RecordsSucceeded()
    {
        GivenConnection();
        _tester
            .TestAsync(DataProvider.PostgreSql, "Host=db", Arg.Any<CancellationToken>())
            .Returns(new ConnectionTestResult(true, null));

        var result = await _handler.Handle(_command);

        result.Status.ShouldBe(ConnectionCheckStatus.Succeeded);
        await _writeService.Received(1).RecordCheckAsync(
            Arg.Any<Guid>(),
            ConnectionCheckStatus.Succeeded,
            Arg.Any<DateTime>(),
            null,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnreachableTarget_RecordsFailedWithReason()
    {
        GivenConnection();
        _tester
            .TestAsync(DataProvider.PostgreSql, "Host=db", Arg.Any<CancellationToken>())
            .Returns(new ConnectionTestResult(false, "refused"));

        var result = await _handler.Handle(_command);

        result.Status.ShouldBe(ConnectionCheckStatus.Failed);
        result.Error.ShouldBe("refused");
    }

    [Fact]
    public async Task Handle_Draft_TestsTheFormWithoutSavingOrNotFound()
    {
        var draft = new ConnectionPartsInput("db", 5432, "app", "user", "secret", null);
        _tester
            .TestAsync(DataProvider.PostgreSql, Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new ConnectionTestResult(true, null));

        var result = await _handler.Handle(_command with { Parts = draft });

        result.Status.ShouldBe(ConnectionCheckStatus.Succeeded);
        await _writeService.DidNotReceiveWithAnyArgs().RecordCheckAsync(
            default,
            default,
            default,
            default,
            default);
    }

    [Fact]
    public async Task Handle_DraftWithoutPassword_KeepsTheStoredPassword()
    {
        GivenConnection();
        _protector.Unprotect("cipher").Returns("Host=db;Password=stored");
        _tester
            .TestAsync(DataProvider.PostgreSql, Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new ConnectionTestResult(true, null));
        var draft = new ConnectionPartsInput("other", null, "app", "user", null, null);

        await _handler.Handle(_command with { Parts = draft });

        await _tester.Received(1).TestAsync(
            DataProvider.PostgreSql,
            Arg.Is<string>(x => x != null && x.Contains("Password=stored") && x.Contains("other")),
            Arg.Any<CancellationToken>());
    }
}
