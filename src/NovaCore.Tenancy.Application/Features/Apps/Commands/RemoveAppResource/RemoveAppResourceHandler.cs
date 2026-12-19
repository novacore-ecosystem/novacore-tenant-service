using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

public sealed class RemoveAppResourceHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveAppResourceCommand>
{
    public async Task Handle(
        RemoveAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.RemoveResourceAsync(
                    request.Id,
                    language,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
