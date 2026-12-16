using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

public sealed class RemoveTenantAppResourceHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveTenantAppResourceCommand>
{
    public async Task Handle(
        RemoveTenantAppResourceCommand request,
        CancellationToken ct = default)
    {
        var language = string.IsNullOrWhiteSpace(request.Language)
            ? null
            : LanguageCode.Create(request.Language);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.RemoveResourceAsync(
                    request.Id,
                    language,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
