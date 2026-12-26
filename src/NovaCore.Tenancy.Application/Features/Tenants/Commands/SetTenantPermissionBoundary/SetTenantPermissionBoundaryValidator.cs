namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantPermissionBoundary;

public sealed class SetTenantPermissionBoundaryValidator : AbstractValidator<SetTenantPermissionBoundaryCommand>
{
    public SetTenantPermissionBoundaryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
