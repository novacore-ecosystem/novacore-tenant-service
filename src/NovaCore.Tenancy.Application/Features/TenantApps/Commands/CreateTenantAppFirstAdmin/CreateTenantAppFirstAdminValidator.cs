namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppFirstAdmin;

public sealed class CreateTenantAppFirstAdminValidator : AbstractValidator<CreateTenantAppFirstAdminCommand>
{
    public CreateTenantAppFirstAdminValidator()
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
