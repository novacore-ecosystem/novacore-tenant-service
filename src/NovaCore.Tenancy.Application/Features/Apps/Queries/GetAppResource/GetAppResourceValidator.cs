namespace NovaCore.Tenancy.Application.Features.Apps.Queries.GetAppResource;

public sealed class GetAppResourceValidator : AbstractValidator<GetAppResourceQuery>
{
    public GetAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.AcceptLanguage)
            .MaximumLength(200);
    }
}
