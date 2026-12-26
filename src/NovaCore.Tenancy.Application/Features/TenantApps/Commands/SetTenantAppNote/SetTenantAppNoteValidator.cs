using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppNote;

public sealed class SetTenantAppNoteValidator : AbstractValidator<SetTenantAppNoteCommand>
{
    public SetTenantAppNoteValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Note)
            .MaximumLength(TenantApp.MaxNoteLength);
    }
}
