namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppLanguage;

public sealed class ResetTenantAppLanguageValidator : AbstractValidator<ResetTenantAppLanguageCommand>
{
    public ResetTenantAppLanguageValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
