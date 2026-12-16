using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class TransferSchedulesService
{
    private readonly OmiseTransport _transport;

    internal TransferSchedulesService(OmiseTransport transport) => _transport = transport;

    /// <summary>List transfer schedules. Returns a list of transfer schedules belonging to your account.</summary>
    public Task<OmiseResponse<ScheduledTransferList>> ListAsync(TransferSchedulesListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferSchedulesApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
