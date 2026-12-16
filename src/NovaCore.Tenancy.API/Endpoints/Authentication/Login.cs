using NovaCore.Tenancy.Application.Features.Auth.Commands.Login;

namespace NovaCore.Tenancy.API.Endpoints.Authentication;

public record LoginRequest(
    string Username,
    string Password);

public sealed class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/auth/login",
                async (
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
            .Produces<ApiResponse<LoginResult>>();
    }
}
