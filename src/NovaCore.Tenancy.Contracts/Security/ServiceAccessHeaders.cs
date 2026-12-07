namespace NovaCore.Tenancy.Contracts.Security;

public static class ServiceAccessHeaders
{
    /// <summary>gRPC metadata entry that carries the service key.</summary>
    public const string ApiKey = "x-service-key";
}
