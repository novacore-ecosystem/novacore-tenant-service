using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Domain.Entities.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetApp;

public sealed class GetAppHandler(
    IAppReadService appReadService) : IQueryHandler<GetAppQuery, AppDetailDto>
{
    public async Task<AppDetailDto> Handle(
        GetAppQuery request,
        CancellationToken ct = default)
    {
        return await appReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(App), request.Id);
    }
}
