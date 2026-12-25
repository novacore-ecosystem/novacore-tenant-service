namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;

public sealed class CheckTenantConnectionValidator : AbstractValidator<CheckTenantConnectionCommand>
{
    public CheckTenantConnectionValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase letters and digits separated by - or _.");

        RuleFor(x => x.Name)
            .Must(ConnectionName.IsValid)
            .WithMessage("Connection name is not valid.");

        When(x => x.Parts is not null, () =>
        {
            RuleFor(x => x.Parts!.Host)
                .NotEmpty();

            RuleFor(x => x.Parts!.Database)
                .NotEmpty();

            RuleFor(x => x.Parts!.Port)
                .InclusiveBetween(1, 65535)
                .When(x => x.Parts!.Port is not null);
        });
    }
}
