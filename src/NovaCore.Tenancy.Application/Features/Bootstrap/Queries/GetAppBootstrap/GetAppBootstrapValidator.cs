namespace NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;

public sealed class GetAppBootstrapValidator : AbstractValidator<GetAppBootstrapQuery>
{
    public GetAppBootstrapValidator()
    {
        RuleFor(x => x.ClientKey)
            .NotEmpty()
            .Length(ClientPublicKey.Length);

        RuleFor(x => x.AcceptLanguage)
            .MaximumLength(200);
    }
}
