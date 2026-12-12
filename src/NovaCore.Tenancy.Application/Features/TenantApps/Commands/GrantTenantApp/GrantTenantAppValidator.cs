namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;

public sealed class GrantTenantAppValidator : AbstractValidator<GrantTenantAppCommand>
{
    public GrantTenantAppValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.AppId)
            .NotEmpty();
    }
}
