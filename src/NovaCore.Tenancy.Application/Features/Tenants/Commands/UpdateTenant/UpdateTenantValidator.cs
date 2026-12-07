namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

public sealed class UpdateTenantValidator : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LogoUrl)
            .MaximumLength(500);

        RuleFor(x => x.FaviconUrl)
            .MaximumLength(500);
    }
}
