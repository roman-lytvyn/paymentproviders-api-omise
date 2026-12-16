using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class RecipientsService
{
    private readonly OmiseTransport _transport;

    internal RecipientsService(OmiseTransport transport) => _transport = transport;

    /// <summary>List recipients. Returns a list of recipients belonging to your account.</summary>
    public Task<OmiseResponse<RecipientList>> ListAsync(RecipientsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a recipient. Creates and returns a new recipient.</summary>
    public Task<OmiseResponse<Recipient>> CreateAsync(RecipientsCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a recipient. Returns the recipient matching :id.</summary>
    public Task<OmiseResponse<Recipient>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a recipient. Returns an updated recipient.</summary>
    public Task<OmiseResponse<Recipient>> UpdateAsync(string id, RecipientsUpdateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a recipient. Destroys the recipient matching :id.</summary>
    public Task<OmiseResponse<Recipient>> DeleteAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Mark a recipient as verified. This endpoint allows you to manually mark a recipient as verified. This can be useful for testing purposes. This endpoint works in test mode only. A live recipient returns recipient is not in test mode.</summary>
    public Task<OmiseResponse<Recipient>> VerifyAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecipientsApi.Verify(id, _transport.Headers(requestOptions), cancellationToken));
}
