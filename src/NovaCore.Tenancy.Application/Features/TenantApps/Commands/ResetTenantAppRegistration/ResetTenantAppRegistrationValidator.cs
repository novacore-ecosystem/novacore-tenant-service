namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppRegistration;

public sealed class ResetTenantAppRegistrationValidator : AbstractValidator<ResetTenantAppRegistrationCommand>
{
    public ResetTenantAppRegistrationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
