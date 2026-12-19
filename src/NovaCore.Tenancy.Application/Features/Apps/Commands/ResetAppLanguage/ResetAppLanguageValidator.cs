namespace NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppLanguage;

public sealed class ResetAppLanguageValidator : AbstractValidator<ResetAppLanguageCommand>
{
    public ResetAppLanguageValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
