namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;

public sealed class SetTenantAppSettingsValidator : AbstractValidator<SetTenantAppSettingsCommand>
{
    public SetTenantAppSettingsValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
