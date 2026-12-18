using NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

namespace NovaCore.Tenancy.API.Endpoints.Authentication;

public record LoginRequest(
    string Username,
    string Password);

public sealed class LoginEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Operator Login API",
        "",
        "## User story",
        "As a user with the right permission, I can login.",
        "",
        "## Notes",
        "- Public endpoint.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (
            [FromBody] LoginRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new LoginCommand(
                request.Username,
                request.Password);
            var result = await sender.Send(command, ct);
            return ApiResponse<LoginResult>.Ok(result);
        })
        .WithTags("Authentication")
        .AllowAnonymous()
        .RequireRateLimiting(DependencyInjection.LoginRateLimit)
        .WithSummary("Tenancy_Login")
        .WithDisplayName("Operator Login API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<LoginResult>>();
    }
}
