using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Domain.Entities.Apps;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;

public sealed class CreateAppHandler(
    IAppReadService appReadService,
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateAppCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateAppCommand request,
        CancellationToken ct = default)
    {
        var code = AppCode.Create(request.Code);
        var isCodeTaken = await appReadService.IsCodeTakenAsync(code, ct);
        if (isCodeTaken)
            throw new ConflictException($"App code '{code.Value}' already exists.");

        var app = App.Create(
            code,
            request.Name.Trim(),
            request.Description?.Trim());

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.AddAsync(app, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        return app.Id;
    }
}
