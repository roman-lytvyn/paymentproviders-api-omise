using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class TransfersService
{
    private readonly OmiseTransport _transport;

    internal TransfersService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve a transfer. Returns the transfer matching :id.</summary>
    public Task<OmiseResponse<Transfer>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Callback. Returns the status of the transfer (success/failure)</summary>
    public Task<OmiseResponse<Transfer>> CallbackAsync(string id, TransfersCallbackRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Callback(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a transfer. Destroys the transfer matching :id.</summary>
    public Task<OmiseResponse<Transfer>> DeleteAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List transfers. Returns a list of transfers belonging to your account.</summary>
    public Task<OmiseResponse<TransferList>> ListAsync(TransfersListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a transfer. Creates and returns a new transfer.</summary>
    public Task<OmiseResponse<Transfer>> CreateAsync(TransfersCreateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Mark a transfer as paid. This endpoint allows you to manually mark a test transfer as paid. This can be useful for testing purposes.</summary>
    public Task<OmiseResponse<Transfer>> MarkAsPaidAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.MarkAsPaid(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Mark a transfer as sent. This endpoint allows you to manually mark a test transfer as sent. This can be useful for testing purposes.</summary>
    public Task<OmiseResponse<Transfer>> MarkAsSentAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.MarkAsSent(id, _transport.Headers(requestOptions), cancellationToken));
}
