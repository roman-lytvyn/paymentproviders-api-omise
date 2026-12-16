using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class AccountService
{
    private readonly OmiseTransport _transport;

    internal AccountService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve account information. Returns information about the account. Both test and live keys return the same account.</summary>
    public Task<OmiseResponse<Account>> GetAsync(OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountApi.Get(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update account information. Updates and returns information about the account.</summary>
    public Task<OmiseResponse<Account>> UpdateAsync(AccountUpdateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountApi.Update(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update API version. Updates API version to the latest version (see API Versioning) Note: This is an internal API used by the dashboard.</summary>
    public Task<OmiseResponse<Account>> UpdateApiVersionAsync(AccountUpdateApiVersionRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountApi.UpdateApiVersion(request, _transport.Headers(requestOptions), cancellationToken));
}
