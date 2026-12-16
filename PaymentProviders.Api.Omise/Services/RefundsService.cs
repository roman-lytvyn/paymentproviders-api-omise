using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class RefundsService
{
    private readonly OmiseTransport _transport;

    internal RefundsService(OmiseTransport transport) => _transport = transport;

    /// <summary>List refunds for charge. Returns a list of refunds belonging to charge matching :id.</summary>
    public Task<OmiseResponse<RefundList>> ListForChargeAsync(string id, RefundsListForChargeOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.ListForCharge(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a refund. Creates and returns a new refund on charge matching :id.</summary>
    public Task<OmiseResponse<Refund>> CreateAsync(string id, RefundsCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List refunds. Returns a list of refunds belonging to your account.</summary>
    public Task<OmiseResponse<RefundList>> ListAsync(RefundsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a refund. Returns the refund matching :refund_id belonging to charge matching :id.</summary>
    public Task<OmiseResponse<Refund>> GetAsync(string id, string refundId, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(id, refundId, _transport.Headers(requestOptions), cancellationToken));
}
