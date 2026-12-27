using Grpc.Core;
using Grpc.Net.Client;

using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Infrastructure.Accounts.Provisioning;

namespace NovaCore.Tenancy.Infrastructure.Accounts;

/// <summary>
/// Calls the account service by gRPC to prepare the accounts of a tenant app
/// </summary>
internal sealed class AccountProvisioningClient : IAccountProvisioning, IDisposable
{
    private readonly GrpcChannel? _channel;
    private readonly AccountProvisioningGrpcService.AccountProvisioningGrpcServiceClient? _client;
    private readonly Metadata _headers;

    public AccountProvisioningClient(IOptions<AccountProvisioningOptions> options)
    {
        var value = options.Value;
        _headers = new Metadata { { HeaderKeyConstant.ServiceKey, value.ServiceKey } };
        if (string.IsNullOrWhiteSpace(value.Url)) return;

        _channel = GrpcChannel.ForAddress(value.Url);
        _client = new AccountProvisioningGrpcService.AccountProvisioningGrpcServiceClient(_channel);
    }

    public async Task SeedAppRolesAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default)
    {
        var request = new SeedAppRolesRequest
        {
            TenantId = tenantId.ToString(),
            AppId = appId.ToString(),
        };

        await CallAsync(() => Client().SeedAppRolesAsync(
            request,
            _headers,
            cancellationToken: ct).ResponseAsync);
    }

    public async Task<Guid> CreateAdminAsync(
        Guid tenantId,
        Guid appId,
        string email,
        string name,
        CancellationToken ct = default)
    {
        var request = new CreateAdminRequest
        {
            TenantId = tenantId.ToString(),
            AppId = appId.ToString(),
            Email = email,
            Name = name,
        };

        var response = await CallAsync(() => Client().CreateAdminAsync(
            request,
            _headers,
            cancellationToken: ct).ResponseAsync);

        return Guid.Parse(response.AccountId);
    }

    public async Task<TenantAppAdminDto[]> ListAdminsAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default)
    {
        var request = new ListAdminsRequest
        {
            TenantId = tenantId.ToString(),
            AppId = appId.ToString(),
        };

        var response = await CallAsync(() => Client().ListAdminsAsync(
            request,
            _headers,
            cancellationToken: ct).ResponseAsync);

        return [.. response.Admins.Select(x => new TenantAppAdminDto(
            Guid.Parse(x.AccountId),
            x.Email,
            x.Name,
            x.Status))];
    }

    public async Task<string> CheckAdminEmailAsync(
        Guid tenantId,
        Guid appId,
        string email,
        CancellationToken ct = default)
    {
        var request = new CheckAdminEmailRequest
        {
            TenantId = tenantId.ToString(),
            AppId = appId.ToString(),
            Email = email,
        };

        var response = await CallAsync(() => Client().CheckAdminEmailAsync(
            request,
            _headers,
            cancellationToken: ct).ResponseAsync);

        return response.State;
    }

    public void Dispose() => _channel?.Dispose();

    private AccountProvisioningGrpcService.AccountProvisioningGrpcServiceClient Client()
        => _client ?? throw new InvalidOperationException(
            "AccountProvisioning:Url is not configured.");

    private static async Task<T> CallAsync<T>(Func<Task<T>> call)
    {
        try
        {
            return await call();
        }
        catch (RpcException e)
        {
            throw e.StatusCode switch
            {
                StatusCode.AlreadyExists => new ConflictException(e.Status.Detail),
                StatusCode.NotFound => new NotFoundException("Account", e.Status.Detail),
                StatusCode.InvalidArgument or StatusCode.FailedPrecondition
                    => new BadRequestException(e.Status.Detail),
                _ => new InvalidOperationException(
                    $"The account service call failed: {e.StatusCode}.", e),
            };
        }
    }
}
