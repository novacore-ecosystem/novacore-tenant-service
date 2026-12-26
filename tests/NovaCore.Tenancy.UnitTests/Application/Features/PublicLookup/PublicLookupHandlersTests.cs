using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.PublicLookup;
using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;
using NovaCore.Tenancy.Application.Features.PublicLookup.Queries.GetPublicClientKey;
using NovaCore.Tenancy.Application.Features.PublicLookup.Queries.SearchPublicTenants;

namespace NovaCore.Tenancy.UnitTests.Application.Features.PublicLookup;

public sealed class PublicLookupHandlersTests
{
    private readonly IPublicLookupReadService _reads = Substitute.For<IPublicLookupReadService>();

    [Fact]
    public async Task SearchPublicTenants_TrimsTheTerm()
    {
        _reads
            .SearchTenantsAsync("acme", 10, Arg.Any<CancellationToken>())
            .Returns([new PublicTenantDto("acme", "Acme")]);

        var result = await new SearchPublicTenantsHandler(_reads)
            .Handle(new SearchPublicTenantsQuery("  acme ", 10));

        result.ShouldHaveSingleItem().Code.ShouldBe("acme");
    }

    [Theory]
    [InlineData("", 10, false)]
    [InlineData("a", 10, false)]
    [InlineData("ac", 10, true)]
    [InlineData("ac", 21, false)]
    [InlineData("ac", 0, false)]
    public void SearchPublicTenantsValidator_Limits(
        string search,
        int take,
        bool expected)
    {
        var result = new SearchPublicTenantsValidator()
            .Validate(new SearchPublicTenantsQuery(search, take));

        result.IsValid.ShouldBe(expected);
    }

    [Fact]
    public async Task GetPublicClientKey_Found_ReturnsTheKey()
    {
        _reads
            .FindClientKeyAsync(
                "acme",
                "account",
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns("pk_live");

        var result = await new GetPublicClientKeyHandler(_reads, TimeProvider.System)
            .Handle(new GetPublicClientKeyQuery("acme", "account"));

        result.ClientKey.ShouldBe("pk_live");
    }

    [Fact]
    public async Task GetPublicClientKey_Missing_ThrowsNotFound()
    {
        _reads
            .FindClientKeyAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns((string?)null);

        var act = () => new GetPublicClientKeyHandler(_reads, TimeProvider.System)
            .Handle(new GetPublicClientKeyQuery("none", "account"));

        await Should.ThrowAsync<NotFoundException>(act);
    }
}
