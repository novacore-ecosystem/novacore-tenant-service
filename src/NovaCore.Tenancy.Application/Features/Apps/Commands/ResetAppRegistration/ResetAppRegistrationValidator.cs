namespace NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppRegistration;

public sealed class ResetAppRegistrationValidator : AbstractValidator<ResetAppRegistrationCommand>
{
    public ResetAppRegistrationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
