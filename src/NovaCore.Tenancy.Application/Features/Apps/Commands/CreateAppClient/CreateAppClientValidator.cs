namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;

public sealed class CreateAppClientValidator : AbstractValidator<CreateAppClientCommand>
{
    public CreateAppClientValidator()
    {
        RuleFor(x => x.AppId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
    }
}
