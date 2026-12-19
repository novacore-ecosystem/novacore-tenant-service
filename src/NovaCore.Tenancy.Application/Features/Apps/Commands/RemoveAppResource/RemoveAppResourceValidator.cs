using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RemoveAppResource;

public sealed class RemoveAppResourceValidator : AbstractValidator<RemoveAppResourceCommand>
{
    public RemoveAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .Must(x => x is null || LanguageCode.IsValid(x));
    }
}
