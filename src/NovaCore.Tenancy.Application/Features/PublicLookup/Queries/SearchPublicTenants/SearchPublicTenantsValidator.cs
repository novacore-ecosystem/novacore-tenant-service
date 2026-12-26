namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.SearchPublicTenants;

public sealed class SearchPublicTenantsValidator : AbstractValidator<SearchPublicTenantsQuery>
{
    public const int MinSearchLength = 2;
    public const int MaxTake = 20;

    public SearchPublicTenantsValidator()
    {
        RuleFor(x => x.Search)
            .NotEmpty()
            .MinimumLength(MinSearchLength)
            .MaximumLength(200);

        RuleFor(x => x.Take)
            .InclusiveBetween(1, MaxTake);
    }
}
