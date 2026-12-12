namespace NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

public sealed class UpdateAppValidator : AbstractValidator<UpdateAppCommand>
{
    public UpdateAppValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}
