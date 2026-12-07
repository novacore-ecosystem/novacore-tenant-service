namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenants;

public sealed class ListTenantsValidator : AbstractValidator<ListTenantsQuery>
{
    private const int _maxPageSize = 100;

    public ListTenantsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200);

        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, _maxPageSize);
    }
}
