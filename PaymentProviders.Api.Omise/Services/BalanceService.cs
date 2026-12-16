using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class BalanceService
{
    private readonly OmiseTransport _transport;

    internal BalanceService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve the balance. Returns the current balance of the account.</summary>
    public Task<OmiseResponse<Balance>> GetAsync(OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BalanceApi.Get(_transport.Headers(requestOptions), cancellationToken));
}
