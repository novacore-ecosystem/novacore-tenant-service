using Grpc.Core;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Domain.Exceptions;
using NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;
using NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;
using NovaCore.Tenancy.Contracts.Configuration;
using NovaCore.Tenancy.Contracts.Grpc;

namespace NovaCore.Tenancy.API.GrpcServices;

public sealed class TenantCatalogGrpcService(ISender sender) : TenantCatalog.TenantCatalogBase
{
    public override async Task<TenantConfigurationReply> GetTenantConfiguration(
        GetTenantConfigurationRequest request,
        ServerCallContext context)
    {
        Guid? tenantId = Guid.TryParse(request.TenantId, out var id) ? id : null;
        var query = new GetTenantConfigurationQuery(
            request.ServiceCode,
            tenantId,
            request.TenantCode);

        var document = await SendAsync(query, context.CancellationToken);

        return ToReply(document);
    }

    public override async Task<ListTenantConfigurationsReply> ListTenantConfigurations(
        ListTenantConfigurationsRequest request,
        ServerCallContext context)
    {
        var query = new ListTenantConfigurationsQuery(request.ServiceCode);
        var documents = await SendAsync(query, context.CancellationToken);

        var reply = new ListTenantConfigurationsReply();
        reply.Tenants.AddRange(documents.Select(ToReply));

        return reply;
    }

    /// <summary>
    /// Dispatches a request, translating expected failures to gRPC statuses.
    /// </summary>
    /// <param name="request">Application request</param>
    /// <returns>The response</returns>
    private async Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken ct = default)
    {
        // TEMP-BB: move to NovaCore.BuildingBlock.Grpc, its error interceptor reports these as internal errors
        try
        {
            return await sender.Send(request, ct);
        }
        catch (NotFoundException ex)
        {
            throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
        }
        catch (DomainException ex)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
    }

    /// <summary>
    /// Maps a document to its wire form.
    /// </summary>
    /// <param name="document">Configuration document</param>
    /// <returns>The reply</returns>
    private static TenantConfigurationReply ToReply(TenantConfigurationDocument document)
    {
        var reply = new TenantConfigurationReply
        {
            TenantId = document.TenantId.ToString(),
            TenantCode = document.TenantCode,
            Name = document.Name,
            Status = document.Status,
            Version = document.Version,
        };

        reply.Connections.AddRange(document.Connections.Select(x => new ConnectionReply
        {
            Name = x.Name,
            Provider = x.Provider,
            EncryptedValue = x.EncryptedValue,
        }));

        reply.Settings.AddRange(document.Settings.Select(x => new SettingReply
        {
            Key = x.Key,
            Value = x.Value,
            IsSecret = x.IsSecret,
        }));

        return reply;
    }
}
