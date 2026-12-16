using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class DisputesService
{
    private readonly OmiseTransport _transport;

    internal DisputesService(OmiseTransport transport) => _transport = transport;

    /// <summary>Accept a dispute. Accepts the dispute matching :id.</summary>
    public Task<OmiseResponse<Dispute>> AcceptAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Accept(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Close a dispute. Closes the dispute with status open or pending and matching :id with the new status won or lost.</summary>
    public Task<OmiseResponse<Dispute>> CloseAsync(string id, DisputesCloseRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Close(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List closed disputes. Returns a list of closed (won or lost) disputes belonging to your account.</summary>
    public Task<OmiseResponse<DisputeList>> ListClosedAsync(DisputesListClosedOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListClosed(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a dispute. Returns the created dispute for charge matching :id.</summary>
    public Task<OmiseResponse<Dispute>> CreateForChargeAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.CreateForCharge(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List disputes. Returns a list of disputes belonging to your account.</summary>
    public Task<OmiseResponse<DisputeList>> ListAsync(DisputesListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List open disputes. Returns a list of open disputes belonging to your account.</summary>
    public Task<OmiseResponse<DisputeList>> ListOpenAsync(DisputesListOpenOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListOpen(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List pending disputes. Returns a list of pending disputes belonging to your account.</summary>
    public Task<OmiseResponse<DisputeList>> ListPendingAsync(DisputesListPendingOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListPending(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a dispute. Returns the dispute matching :id.</summary>
    public Task<OmiseResponse<Dispute>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a dispute. Returns the updated dispute matching :id. Only open disputes can be updated, and updating a dispute message changes its status to pending.</summary>
    public Task<OmiseResponse<Dispute>> UpdateAsync(string id, DisputesUpdateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
