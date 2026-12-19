using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;

public sealed class SetAppResourceValidator : AbstractValidator<SetAppResourceCommand>
{
    public SetAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .Must(x => x is null || LanguageCode.IsValid(x));
    }
}
