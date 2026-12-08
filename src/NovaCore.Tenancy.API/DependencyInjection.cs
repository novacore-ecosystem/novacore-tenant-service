using System.Threading.RateLimiting;

using Microsoft.AspNetCore.RateLimiting;

using NovaCore.BuildingBlock.Grpc.Interceptors;
using NovaCore.BuildingBlock.Grpc.Server;
using NovaCore.BuildingBlock.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.Web;
using NovaCore.BuildingBlock.Web.Carter;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.Tenancy.Infrastructure.Security.Jwt;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;

namespace NovaCore.Tenancy.API;

public static class DependencyInjection
{
    /// <summary>Rate limit policy of sign-in attempts.</summary>
    internal const string LoginRateLimit = "login";

    /// <summary>CORS policy of browser callers.</summary>
    internal const string CorsPolicy = "browser";

    internal static readonly BuildingBlockWebOptions WebOptions = new()
    {
        ServiceTitle = "NovaCore Tenant Service",
        ServiceDescription = "Tenant catalog, app grants and tenant configuration API",
        SwaggerRoutePrefix = "/api/tenancy",
        ContactUrl = "http://localhost:5100",
        SwaggerUiTitle = "Tenant Service",
        IncludeJwtBearerSwaggerAuth = true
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
            .AddOperatorAuthentication(configuration)
            .AddBuildingBlockAuthorization()
            .AddSwaggerDocumentation(WebOptions)
            .AddCors(configuration)
            .AddCarterModules(typeof(DependencyInjection))
            .AddHealthCheckServices()
            .AddLoginRateLimit()
            .AddServiceGrpc(configuration);

        return services;
    }

    /// <summary>
    /// Validates operator tokens.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddOperatorAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration.GetSection(JwtSettings.Section).Get<JwtSettings>()
            ?? throw new InvalidOperationException("Jwt is not configured.");

        services.AddJwtBearerAuthentication(settings);

        return services;
    }

    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }

    /// <summary>
    /// Reads the browser origins.
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetAllowedOrigins(IConfiguration configuration)
        => configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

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
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddServiceGrpc(
        this IServiceCollection services,
        IConfiguration configuration)
        => services.AddGrpcServer(options => options.Interceptors.Add<ServiceKeyInterceptor>(
            configuration["ServiceAccess:ApiKey"] ?? string.Empty));
}
