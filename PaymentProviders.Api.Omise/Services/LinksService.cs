using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class LinksService
{
    private readonly OmiseTransport _transport;

    internal LinksService(OmiseTransport transport) => _transport = transport;

    /// <summary>List charges for a link. Returns a list of charges associated with a link.</summary>
    public Task<OmiseResponse<ChargeList>> ListChargesAsync(string id, LinksListChargesOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinksApi.ListCharges(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List links.</summary>
    public Task<OmiseResponse<LinkList>> ListAsync(LinksListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinksApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a link.</summary>
    public Task<OmiseResponse<Link>> CreateAsync(LinksCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a link.</summary>
    public Task<OmiseResponse<Link>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
