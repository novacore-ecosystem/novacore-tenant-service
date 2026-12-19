using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.MergeAppResource;

public sealed class MergeAppResourceHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<MergeAppResourceCommand>
{
    public async Task Handle(
        MergeAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.MergeResourceAsync(
                    request.Id,
                    language,
                    request.Configuration,
                    request.Dictionary,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
