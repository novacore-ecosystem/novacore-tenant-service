using System.Text.Json;

using Grpc.Core;

using NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetClientSettings;
using NovaCore.Tenancy.Application.Features.Configurations.Queries.GetTenantConfiguration;
using NovaCore.Tenancy.Application.Features.Configurations.Queries.ListTenantConfigurations;
using NovaCore.BuildingBlock.Contract.Tenants.Cache;
using NovaCore.BuildingBlock.Contract.Grpc.Tenants.V1;
using NovaCore.BuildingBlock.SharedKernel.Serialization;

namespace NovaCore.Tenancy.API.GrpcServices;

public sealed class TenantCatalogGrpcService(
    ISender sender) : TenantGrpcService.TenantGrpcServiceBase
{
    public override async Task<TenantConfigurationReply> GetTenantConfiguration(
        GetTenantConfigurationRequest request,
        ServerCallContext context)
    {
        Guid? tenantId = Guid.TryParse(request.TenantId, out var id)
            ? id
            : null;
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
        var tenants = documents
            .Select(ToReply);
        reply.Tenants.AddRange(tenants);

        return reply;
    }

    public override async Task<ClientSettingsReply> GetClientSettings(
        GetClientSettingsRequest request,
        ServerCallContext context)
    {
        var query = new GetClientSettingsQuery(request.ClientKey);
        var document = await sender.Send(query, context.CancellationToken);

        return new ClientSettingsReply
        {
            DocumentJson = JsonSerializer.Serialize(
                document,
                JsonSerializerConfiguration.Default),
        };
    }

    /// <summary>
    /// Maps a document to its wire form
    /// </summary>
    /// <param name="document">Configuration document</param>
    /// <returns>The reply</returns>
    private static TenantConfigurationReply ToReply(
        TenantConfigurationDocument document)
    {
        var reply = new TenantConfigurationReply
        {
            TenantId = document.TenantId.ToString(),
            TenantCode = document.TenantCode,
            Name = document.Name,
            Status = document.Status,
            Version = document.Version,
        };

        var connections = document.Connections
            .Select(x => new ConnectionReply
            {
                Name = x.Name,
                Provider = x.Provider,
                EncryptedValue = x.EncryptedValue,
            });
        reply.Connections.AddRange(connections);

        var settings = document.Settings
            .Select(x => new SettingReply
            {
                Key = x.Key,
                Value = x.Value,
                IsSecret = x.IsSecret,
            });
        reply.Settings.AddRange(settings);

        return reply;
    }
}
