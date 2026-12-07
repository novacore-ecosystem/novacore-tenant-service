using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;

public sealed class GetTenantConfigurationValidator : AbstractValidator<GetTenantConfigurationQuery>
{
    public GetTenantConfigurationValidator()
    {
        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase snake_case.");

        RuleFor(x => x.TenantCode)
            .Must(TenantCode.IsValid)
            .WithMessage("A tenant id or a valid tenant code is required.")
            .When(x => x.TenantId is null);
    }
}
