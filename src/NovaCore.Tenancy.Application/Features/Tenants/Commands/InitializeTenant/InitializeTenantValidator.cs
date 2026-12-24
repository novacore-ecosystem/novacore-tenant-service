namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.InitializeTenant;

public sealed class InitializeTenantValidator : AbstractValidator<InitializeTenantCommand>
{
    public InitializeTenantValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();
    }
}
