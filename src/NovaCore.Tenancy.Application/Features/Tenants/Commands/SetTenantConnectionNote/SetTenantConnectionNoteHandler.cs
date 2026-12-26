using NovaCore.Tenancy.Application.Abstractions.Persistence.Services;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnectionNote;

public sealed class SetTenantConnectionNoteHandler(
    IServiceReadService serviceReadService,
    ITenantConnectionWriteService connectionWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetTenantConnectionNoteCommand>
{
    public async Task Handle(
        SetTenantConnectionNoteCommand request,
        CancellationToken ct = default)
    {
        var serviceCode = ServiceCode.Create(request.ServiceCode);
        var serviceId = await serviceReadService.FindActiveIdAsync(serviceCode, ct)
            ?? throw new NotFoundException("Service", serviceCode.Value);

        // The note is not part of any served configuration, so the tenant version stays
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await connectionWriteService.SetNoteAsync(
                    request.TenantId,
                    serviceId,
                    ConnectionName.Create(request.Name),
                    request.Note,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
