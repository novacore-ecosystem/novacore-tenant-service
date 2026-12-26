using NovaCore.Tenancy.Domain.TenantConnections;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnectionNote;

public sealed class SetTenantConnectionNoteValidator : AbstractValidator<SetTenantConnectionNoteCommand>
{
    public SetTenantConnectionNoteValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.ServiceCode)
            .Must(ServiceCode.IsValid)
            .WithMessage("Service code must be lowercase letters and digits separated by - or _.");

        RuleFor(x => x.Name)
            .Must(ConnectionName.IsValid)
            .WithMessage("Connection name is not valid.");

        RuleFor(x => x.Note)
            .MaximumLength(TenantConnection.MaxNoteLength);
    }
}
