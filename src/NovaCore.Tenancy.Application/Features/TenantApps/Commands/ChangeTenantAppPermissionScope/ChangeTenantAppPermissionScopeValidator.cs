namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;

public sealed class ChangeTenantAppPermissionScopeValidator : AbstractValidator<ChangeTenantAppPermissionScopeCommand>
{
    private const string _keyFormat = "^[a-z][a-z0-9-]*(:[a-z][a-z0-9-]*){1,2}$";

    public ChangeTenantAppPermissionScopeValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Grant)
            .NotNull();

        RuleFor(x => x.Revoke)
            .NotNull();

        RuleForEach(x => x.Grant)
            .Matches(_keyFormat)
            .MaximumLength(150);

        RuleFor(x => x)
            .Must(x => !x.Grant.Intersect(x.Revoke).Any())
            .When(x => x.Grant is not null && x.Revoke is not null)
            .WithMessage("A permission cannot be granted and revoked in one request.");
    }
}
