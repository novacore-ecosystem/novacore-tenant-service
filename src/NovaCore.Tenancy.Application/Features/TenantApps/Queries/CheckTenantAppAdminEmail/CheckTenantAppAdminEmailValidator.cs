namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.CheckTenantAppAdminEmail;

public sealed class CheckTenantAppAdminEmailValidator : AbstractValidator<CheckTenantAppAdminEmailQuery>
{
    public CheckTenantAppAdminEmailValidator()
    {
        RuleFor(x => x.TenantAppId)
            .NotEmpty();

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
    }
}
