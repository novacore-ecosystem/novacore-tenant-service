using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

public sealed class SetAppResourceHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetAppResourceCommand>
{
    public async Task Handle(
        SetAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language) ? null : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await appWriteService.UpdateAsync(
                request.Id,
                app =>
                {
                    var current = app.Resources.FirstOrDefault(x => x.LanguageCode == language);

                    app.SetResource(
                        language,
                        request.ConfigurationJson ?? current?.ConfigurationJson ?? "{}",
                        request.DictionaryJson ?? current?.DictionaryJson ?? "{}");
                },
                ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);
    }
}
