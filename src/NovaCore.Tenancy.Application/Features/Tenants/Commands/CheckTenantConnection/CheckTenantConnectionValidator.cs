namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;

public sealed class CheckTenantConnectionValidator : AbstractValidator<CheckTenantConnectionCommand>
{
    public CheckTenantConnectionValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase snake_case.");

        RuleFor(x => x.Name)
            .Must(ConnectionName.IsValid)
            .WithMessage("Connection name is not valid.");
    }
}
