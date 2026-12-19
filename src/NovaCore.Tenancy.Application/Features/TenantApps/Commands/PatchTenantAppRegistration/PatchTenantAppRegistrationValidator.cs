namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppRegistration;

public sealed class PatchTenantAppRegistrationValidator : AbstractValidator<PatchTenantAppRegistrationCommand>
{
    public PatchTenantAppRegistrationValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Patch)
            .NotNull();
    }
}
