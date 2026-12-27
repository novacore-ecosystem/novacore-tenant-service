namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppAdmin;

public sealed class CreateTenantAppAdminValidator : AbstractValidator<CreateTenantAppAdminCommand>
{
    public CreateTenantAppAdminValidator()
    {
        RuleFor(x => x.TenantAppId)
            .NotEmpty();

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Name)
            .MaximumLength(200);
    }
}
