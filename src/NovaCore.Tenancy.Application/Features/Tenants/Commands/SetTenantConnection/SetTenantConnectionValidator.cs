using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed class SetTenantConnectionValidator : AbstractValidator<SetTenantConnectionCommand>
{
    public SetTenantConnectionValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase snake_case.");

        RuleFor(x => x.Name)
            .Must(ConnectionName.IsValid)
            .WithMessage("Connection name is not valid.");

        RuleFor(x => x.Provider)
            .IsInEnum();

        RuleFor(x => x.ConnectionString)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
