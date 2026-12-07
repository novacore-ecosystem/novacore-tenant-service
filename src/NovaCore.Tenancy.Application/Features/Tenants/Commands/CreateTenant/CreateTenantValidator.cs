using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

public sealed class CreateTenantValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantValidator()
    {
        RuleFor(x => x.Code)
            .Must(TenantCode.IsValid)
            .WithMessage("Code must be lowercase snake_case.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LogoUrl)
            .MaximumLength(500);

        RuleFor(x => x.FaviconUrl)
            .MaximumLength(500);
    }
}
