namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantStatus;

public sealed class SetTenantStatusValidator : AbstractValidator<SetTenantStatusCommand>
{
    public SetTenantStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
