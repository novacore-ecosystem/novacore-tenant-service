namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed class SetTenantConnectionValidator : AbstractValidator<SetTenantConnectionCommand>
{
    public SetTenantConnectionValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase letters and digits separated by - or _.");

        RuleFor(x => x.Name)
            .Must(ConnectionName.IsValid)
            .WithMessage("Connection name is not valid.");

        RuleFor(x => x.Provider)
            .IsInEnum();

        RuleFor(x => x.ConnectionString)
            .MaximumLength(2000);

        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.ConnectionString) || x.Parts is not null)
            .WithMessage("Send a connection string or its parts.");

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
