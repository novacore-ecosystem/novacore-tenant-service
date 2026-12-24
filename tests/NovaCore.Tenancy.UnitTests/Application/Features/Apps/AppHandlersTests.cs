using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;
using NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;
using NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;
using NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppRegistration;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Domain.Apps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Apps;

public sealed class AppHandlersTests
{
    private readonly IAppReadService _reads = Substitute.For<IAppReadService>();
    private readonly IAppWriteService _writes = Substitute.For<IAppWriteService>();
    private readonly IAppClientWriteService _clientWrites = Substitute.For<IAppClientWriteService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public AppHandlersTests()
    {
        _unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
    }

    private static App CreateApp() => App.Create(
        AppCode.Create("console"),
        "Console");

    [Fact]
    public async Task CreateApp_TakenCode_ThrowsConflict()
    {
        _reads
            .IsCodeTakenAsync(Arg.Any<AppCode>(), Arg.Any<CancellationToken>())
            .Returns(true);
        var handler = new CreateAppHandler(
            _reads,
            _writes,
            _unitOfWork);

        await Should.ThrowAsync<ConflictException>(() => handler.Handle(
            new CreateAppCommand(
                "console",
                "Console",
                null)));
    }

    [Fact]
    public async Task CreateApp_Free_StagesAppAndSaves()
    {
        var handler = new CreateAppHandler(
            _reads,
            _writes,
            _unitOfWork);

        await handler.Handle(
            new CreateAppCommand(
                "console",
                " Console ",
                null));

        await _writes.Received(1).AddAsync(
            Arg.Is<App>(x => x!.Name == "Console" && x.Code.Value == "console"),
            Arg.Any<CancellationToken>());
        await _unitOfWork
            .Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PatchAppRegistration_PassesThePatchAndSaves()
    {
        var id = Guid.CreateVersion7();
        var registration = new RegistrationSettings
        {
            RequireApproval = true,
        };
        var handler = new PatchAppRegistrationHandler(_writes, _unitOfWork);

        await handler.Handle(new PatchAppRegistrationCommand(
            id,
            registration));

        await _writes
            .Received(1)
            .PatchRegistrationAsync(
                id,
                registration,
                Arg.Any<CancellationToken>());
        await _unitOfWork
            .Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAppResource_PassesPartsAndLanguage()
    {
        var id = Guid.CreateVersion7();
        var handler = new SetAppResourceHandler(_writes, _unitOfWork);

        await handler.Handle(
            new SetAppResourceCommand(
                id,
                "vi",
                null,
                "{\"k\":\"new\"}"));

        await _writes.Received(1).SetResourceAsync(
            id,
            Arg.Is<LanguageCode?>(x => x!.Value == "vi"),
            null,
            "{\"k\":\"new\"}",
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAppClient_UnknownApp_ThrowsNotFound()
    {
        _reads
            .GetDetailAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((AppDetailDto?)null);
        var handler = new CreateAppClientHandler(
            _reads,
            _clientWrites,
            _unitOfWork);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(
            new CreateAppClientCommand(
                Guid.CreateVersion7(),
                "web",
                null)));
    }

    [Fact]
    public async Task CreateAppClient_Valid_ReturnsGeneratedKey()
    {
        var id = Guid.CreateVersion7();
        _reads
            .GetDetailAsync(id, Arg.Any<CancellationToken>())
            .Returns(
                new AppDetailDto(
                    id,
                    "console",
                    "Console",
                    null,
                    true,
                    false,
                    DateTime.UtcNow,
                    0,
                    "{}",
                    []));
        var handler = new CreateAppClientHandler(
            _reads,
            _clientWrites,
            _unitOfWork);

        var result = await handler.Handle(
            new CreateAppClientCommand(id, " web ", null));

        result.PublicKey.Length.ShouldBe(ClientPublicKey.Length);
        await _clientWrites
            .Received(1)
            .AddAsync(
                Arg.Is<AppClient>(x => x!.Name == "web"),
                Arg.Any<CancellationToken>());
    }
}
