namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.ResetTenantStorage;

public sealed class ResetTenantStorageValidator : AbstractValidator<ResetTenantStorageCommand>
{
    public ResetTenantStorageValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
