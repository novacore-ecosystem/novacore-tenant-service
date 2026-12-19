namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.PatchTenantStorage;

public sealed class PatchTenantStorageValidator : AbstractValidator<PatchTenantStorageCommand>
{
    public PatchTenantStorageValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Patch)
            .NotNull();

        RuleFor(x => x.Patch.QuotaBytes)
            .GreaterThan(0)
            .When(x => x.Patch.QuotaBytes is not null);

        RuleFor(x => x.Patch.MaxFileSizeBytes)
            .GreaterThan(0)
            .When(x => x.Patch.MaxFileSizeBytes is not null);
    }
}
