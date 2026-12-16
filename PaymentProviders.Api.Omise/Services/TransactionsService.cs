using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class TransactionsService
{
    private readonly OmiseTransport _transport;

    internal TransactionsService(OmiseTransport transport) => _transport = transport;

    /// <summary>List transactions. Returns a list of transactions belonging to your account.</summary>
    public Task<OmiseResponse<TransactionList>> ListAsync(TransactionsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a transaction. Returns the transaction matching :id.</summary>
    public Task<OmiseResponse<Transaction>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
