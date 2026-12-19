namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppRegistration;

public sealed class PatchAppRegistrationValidator : AbstractValidator<PatchAppRegistrationCommand>
{
    public PatchAppRegistrationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Patch)
            .NotNull();
    }
}
