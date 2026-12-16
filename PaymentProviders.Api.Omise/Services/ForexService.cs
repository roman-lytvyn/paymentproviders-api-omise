using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class ForexService
{
    private readonly OmiseTransport _transport;

    internal ForexService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve the forex. Returns the current foreign exchange rate. This endpoint is only accessible if multi-currency transactions are enabled.</summary>
    public Task<OmiseResponse<Forex>> GetAsync(string currency, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ForexApi.Get(currency, _transport.Headers(requestOptions), cancellationToken));
}
