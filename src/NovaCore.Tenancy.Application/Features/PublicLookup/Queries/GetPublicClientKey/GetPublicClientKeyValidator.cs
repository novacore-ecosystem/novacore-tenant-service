namespace NovaCore.Tenancy.Application.Features.PublicLookup.Queries.GetPublicClientKey;

public sealed class GetPublicClientKeyValidator : AbstractValidator<GetPublicClientKeyQuery>
{
    public GetPublicClientKeyValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.AppCode)
            .NotEmpty()
            .MaximumLength(100);
    }
}
