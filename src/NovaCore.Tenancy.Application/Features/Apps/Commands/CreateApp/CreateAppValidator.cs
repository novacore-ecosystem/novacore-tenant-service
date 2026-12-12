using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateApp;

public sealed class CreateAppValidator : AbstractValidator<CreateAppCommand>
{
    public CreateAppValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(AppCode.MaxLength);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}
