using System.Threading.RateLimiting;

using Microsoft.AspNetCore.RateLimiting;

using NovaCore.BuildingBlock.Grpc.Server;
using NovaCore.BuildingBlock.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.Web;
using NovaCore.BuildingBlock.Web.Carter;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.Tenancy.API.GrpcServices.Interceptors;

namespace NovaCore.Tenancy.API;

public static class DependencyInjection
{
    /// <summary>Rate limit policy of sign-in attempts.</summary>
    internal const string LoginRateLimit = "login";

    internal static readonly BuildingBlockWebOptions WebOptions = new()
    {
        ServiceTitle = "NovaCore Tenant Service",
        ServiceDescription = "Tenant catalog, app grants and tenant configuration API",
        SwaggerRoutePrefix = "/api/tenancy",
        ContactUrl = "http://localhost:5100",
        SwaggerUiTitle = "Tenant Service",
        IncludeJwtBearerSwaggerAuth = true,
        CorsPolicyName = "AllowAll",
        CorsAppliedPolicyName = "AllowGateway"
    };

    /// <summary>
    /// Registers the HTTP and gRPC surface.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddExceptionHandling()
            .AddCurrentUser()
            .AddJwtBearerAuthentication(configuration)
            .AddBuildingBlockAuthorization()
            .AddSwaggerDocumentation(WebOptions)
            .AddCorsPolicy(WebOptions.CorsPolicyName)
            .AddCarterModules(typeof(DependencyInjection))
            .AddHealthCheckServices()
            .AddLoginRateLimit()
            .AddServiceGrpc();

        return services;
    }

    /// <summary>
    /// Slows down password guessing per caller address.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddLoginRateLimit(this IServiceCollection services)
        => services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(LoginRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                }));
        });

    /// <summary>
    /// Registers gRPC with the caller check.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddServiceGrpc(this IServiceCollection services)
        => services.AddGrpcServer(options => options.Interceptors.Add<ServiceKeyInterceptor>());
}
