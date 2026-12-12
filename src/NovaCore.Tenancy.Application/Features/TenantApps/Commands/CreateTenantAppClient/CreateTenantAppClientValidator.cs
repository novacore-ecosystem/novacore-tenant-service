namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;

public sealed class CreateTenantAppClientValidator : AbstractValidator<CreateTenantAppClientCommand>
{
    public CreateTenantAppClientValidator()
    {
        RuleFor(x => x.TenantAppId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
