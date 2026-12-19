namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppResource;

public sealed class GetTenantAppResourceValidator : AbstractValidator<GetTenantAppResourceQuery>
{
    public GetTenantAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.AcceptLanguage)
            .MaximumLength(200);
    }
}
