using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;

public sealed class SetTenantAppResourceHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetTenantAppResourceCommand>
{
    public async Task Handle(
        SetTenantAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language) ? null : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await tenantAppWriteService.UpdateAsync(
                request.Id,
                tenantApp =>
                {
                    var current = tenantApp.Resources.FirstOrDefault(x => x.LanguageCode == language);

                    tenantApp.SetResource(
                        language,
                        request.ConfigurationJson ?? current?.ConfigurationJson ?? "{}",
                        request.DictionaryJson ?? current?.DictionaryJson ?? "{}");
                },
                ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);
    }
}
