using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class ReceiptsService
{
    private readonly OmiseTransport _transport;

    internal ReceiptsService(OmiseTransport transport) => _transport = transport;

    /// <summary>List receipts. Returns a list of receipts belonging to your account.</summary>
    public Task<OmiseResponse<ReceiptList>> ListAsync(ReceiptsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReceiptsApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a receipt. Returns the receipt matching :id.</summary>
    public Task<OmiseResponse<Receipt>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReceiptsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
