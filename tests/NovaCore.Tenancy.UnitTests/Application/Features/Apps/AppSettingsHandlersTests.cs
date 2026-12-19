using System.Text.Json.Nodes;
using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.Commands.MergeAppResource;
using NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppRegistration;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Apps;

public sealed class AppSettingsHandlersTests
{
    private readonly IAppWriteService _writes = Substitute.For<IAppWriteService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public AppSettingsHandlersTests()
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

    [Fact]
    public async Task ResetAppRegistration_DropsTheGroupAndSaves()
    {
        var id = Guid.CreateVersion7();
        var handler = new ResetAppRegistrationHandler(_writes, _unitOfWork);

        await handler.Handle(new ResetAppRegistrationCommand(id));

        await _writes
            .Received(1)
            .ResetRegistrationAsync(id, Arg.Any<CancellationToken>());
        await _unitOfWork
            .Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MergeAppResource_PassesPartsAndLanguage()
    {
        var id = Guid.CreateVersion7();
        var configuration = JsonNode.Parse("{\"a\":1}")!.AsObject();
        var handler = new MergeAppResourceHandler(_writes, _unitOfWork);

        await handler.Handle(new MergeAppResourceCommand(
            id,
            "vi",
            configuration,
            null));

        await _writes
            .Received(1)
            .MergeResourceAsync(
                id,
                LanguageCode.Create("vi"),
                configuration,
                null,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MergeAppResource_WithoutLanguage_TargetsTheFallback()
    {
        var id = Guid.CreateVersion7();
        var handler = new MergeAppResourceHandler(_writes, _unitOfWork);

        await handler.Handle(new MergeAppResourceCommand(
            id,
            null,
            null,
            null));

        await _writes
            .Received(1)
            .MergeResourceAsync(
                id,
                null,
                null,
                null,
                Arg.Any<CancellationToken>());
    }
}
