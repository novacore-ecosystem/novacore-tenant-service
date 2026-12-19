using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppLanguage;

public sealed class PatchAppLanguageValidator : AbstractValidator<PatchAppLanguageCommand>
{
    public PatchAppLanguageValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Patch)
            .NotNull();

        RuleFor(x => x.Patch.DefaultLanguage)
            .Must(x => x is null || LanguageCode.IsValid(x))
            .When(x => x.Patch is not null);
    }
}
