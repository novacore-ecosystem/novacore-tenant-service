using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppResource;

public sealed class SetTenantAppResourceValidator : AbstractValidator<SetTenantAppResourceCommand>
{
    public SetTenantAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .Must(x => x is null || LanguageCode.IsValid(x));
    }
}
