using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class OccurrencesService
{
    private readonly OmiseTransport _transport;

    internal OccurrencesService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve an occurrence. Returns the occurrence matching :id.</summary>
    public Task<OmiseResponse<Occurrence>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OccurrencesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List occurrences. Returns a list of occurrences belonging to schedule matching :id.</summary>
    public Task<OmiseResponse<OccurrenceList>> ListForScheduleAsync(string id, OccurrencesListForScheduleOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OccurrencesApi.ListForSchedule(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
