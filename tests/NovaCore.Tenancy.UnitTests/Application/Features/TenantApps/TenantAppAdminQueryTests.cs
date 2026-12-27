using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.CheckTenantAppAdminEmail;
using NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppAdmins;

namespace NovaCore.Tenancy.UnitTests.Application.Features.TenantApps;

public sealed class TenantAppAdminQueryTests
{
    private readonly ITenantAppReadService _reads = Substitute.For<ITenantAppReadService>();
    private readonly IAccountProvisioning _accounts = Substitute.For<IAccountProvisioning>();

    [Fact]
    public async Task List_UnknownTenantApp_Throws()
    {
        var handler = new ListTenantAppAdminsHandler(_reads, _accounts);

        await Should.ThrowAsync<NotFoundException>(
            () => handler.Handle(new ListTenantAppAdminsQuery(Guid.CreateVersion7())));
    }

    [Fact]
    public async Task Check_UnknownTenantApp_Throws()
    {
        var handler = new CheckTenantAppAdminEmailHandler(_reads, _accounts);
        var query = new CheckTenantAppAdminEmailQuery(Guid.CreateVersion7(), "admin@mail.com");

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(query));
    }
}
