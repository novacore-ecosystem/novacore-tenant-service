using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

public sealed class RemoveTenantAppResourceValidator : AbstractValidator<RemoveTenantAppResourceCommand>
{
    public RemoveTenantAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .Must(x => x is null || LanguageCode.IsValid(x));
    }
}
