using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.MergeTenantAppResource;

public sealed class MergeTenantAppResourceHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<MergeTenantAppResourceCommand>
{
    public async Task Handle(
        MergeTenantAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.MergeResourceAsync(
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
