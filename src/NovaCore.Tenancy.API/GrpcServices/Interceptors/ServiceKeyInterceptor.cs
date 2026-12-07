using System.Security.Cryptography;
using System.Text;

using Grpc.Core;
using Grpc.Core.Interceptors;

using NovaCore.Tenancy.Contracts.Security;

namespace NovaCore.Tenancy.API.GrpcServices.Interceptors;

// TEMP-BB: move to NovaCore.BuildingBlock.Grpc (service-to-service authentication)
/// <summary>
/// Rejects gRPC calls that do not carry the shared service key.
/// </summary>
public sealed class ServiceKeyInterceptor(IConfiguration configuration) : Interceptor
{
    private const string _configurationKey = "ServiceAccess:ApiKey";

    private readonly byte[] _expected = Hash(configuration[_configurationKey]);
    private readonly bool _isConfigured = !string.IsNullOrWhiteSpace(configuration[_configurationKey]);

    /// <summary>
    /// Checks the key before running the call.
    /// </summary>
    /// <param name="request">Request message</param>
    /// <param name="context">Call context</param>
    /// <param name="continuation">Next handler</param>
    /// <returns>The response</returns>
    public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        var presented = context.RequestHeaders.GetValue(ServiceAccessHeaders.ApiKey);

        // Fails closed when no key is configured
        if (!_isConfigured || !CryptographicOperations.FixedTimeEquals(Hash(presented), _expected))
            throw new RpcException(new Status(StatusCode.Unauthenticated, "A valid service key is required."));

        return continuation(request, context);
    }

    /// <summary>
    /// Hashes a key so comparison does not leak its length.
    /// </summary>
    /// <param name="value">Key</param>
    /// <returns>SHA-256 hash</returns>
    private static byte[] Hash(string? value)
        => SHA256.HashData(Encoding.UTF8.GetBytes(value ?? string.Empty));
}
