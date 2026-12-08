using Grpc.Core;

using NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;
using NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;
using NovaCore.BuildingBlock.Contract.Tenants.Cache;
using NovaCore.BuildingBlock.Contract.Grpc.Tenants.V1;

namespace NovaCore.Tenancy.API.GrpcServices;

public sealed class TenantCatalogGrpcService(ISender sender) : TenantGrpcService.TenantGrpcServiceBase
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

        var document = await sender.Send(query, context.CancellationToken);

        return ToReply(document);
    }

    public override async Task<ListTenantConfigurationsReply> ListTenantConfigurations(
        ListTenantConfigurationsRequest request,
        ServerCallContext context)
    {
        var query = new ListTenantConfigurationsQuery(request.ServiceCode);
        var documents = await sender.Send(query, context.CancellationToken);

        var reply = new ListTenantConfigurationsReply();
        reply.Tenants.AddRange(documents.Select(ToReply));

        return reply;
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
