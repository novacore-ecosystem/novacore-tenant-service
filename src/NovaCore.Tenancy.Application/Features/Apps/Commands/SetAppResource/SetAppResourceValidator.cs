namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

public sealed class SetAppResourceValidator : AbstractValidator<SetAppResourceCommand>
{
    public SetAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .MaximumLength(10);
    }
}
