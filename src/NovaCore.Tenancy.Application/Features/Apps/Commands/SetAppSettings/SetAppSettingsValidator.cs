namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppSettings;

public sealed class SetAppSettingsValidator : AbstractValidator<SetAppSettingsCommand>
{
    public SetAppSettingsValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
