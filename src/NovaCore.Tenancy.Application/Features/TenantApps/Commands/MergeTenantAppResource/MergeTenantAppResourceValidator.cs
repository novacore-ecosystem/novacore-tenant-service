using NovaCore.BuildingBlock.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.MergeTenantAppResource;

public sealed class MergeTenantAppResourceValidator : AbstractValidator<MergeTenantAppResourceCommand>
{
    private const int _maxLength = 200_000;

    public MergeTenantAppResourceValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Language)
            .Must(x => x is null || LanguageCode.IsValid(x));

        RuleFor(x => x.Configuration)
            .Must(x => x is null || x.ToJsonString().Length <= _maxLength);

        RuleFor(x => x.Dictionary)
            .Must(x => x is null || x.ToJsonString().Length <= _maxLength);
    }
}
