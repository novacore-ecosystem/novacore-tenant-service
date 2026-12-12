namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;

public sealed class SetTenantAppStatusValidator : AbstractValidator<SetTenantAppStatusCommand>
{
    public SetTenantAppStatusValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
