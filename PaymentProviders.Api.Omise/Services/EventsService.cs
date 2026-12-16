using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class EventsService
{
    private readonly OmiseTransport _transport;

    internal EventsService(OmiseTransport transport) => _transport = transport;

    /// <summary>List events. Returns a list of events belonging to your account. Because events are always serialized (and stored) according to your account version as of the time of the event, the data attribute for the event list endpoint can contain events spanning several versions.</summary>
    public Task<OmiseResponse<EventList>> ListAsync(EventsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List events for charge. Returns a list of events belonging to charge matching :id.</summary>
    public Task<OmiseResponse<EventList>> ListForChargeAsync(string id, EventsListForChargeOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.ListForCharge(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve an event. Returns the event matching :id.</summary>
    public Task<OmiseResponse<OmiseEvent>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.EventsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
