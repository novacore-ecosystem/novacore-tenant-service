namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppPermissionBoundary;

public sealed class SetTenantAppPermissionBoundaryValidator : AbstractValidator<SetTenantAppPermissionBoundaryCommand>
{
    public SetTenantAppPermissionBoundaryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
