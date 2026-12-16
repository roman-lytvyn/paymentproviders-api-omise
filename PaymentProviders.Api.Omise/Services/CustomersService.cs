using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class CustomersService
{
    private readonly OmiseTransport _transport;

    internal CustomersService(OmiseTransport transport) => _transport = transport;

    /// <summary>List customers. Returns a list of customers belonging to your account.</summary>
    public Task<OmiseResponse<CustomerList>> ListAsync(CustomersListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a customer (and card). Creates and returns a new customer. This endpoint can also create a new card if an unused token is provided for the card parameter.</summary>
    public Task<OmiseResponse<Customer>> CreateAsync(CustomersCreateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a customer. Returns the customer matching :id.</summary>
    public Task<OmiseResponse<Customer>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a customer. Updates and returns the updated customer matching :id.</summary>
    public Task<OmiseResponse<Customer>> UpdateAsync(string id, CustomersUpdateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a customer. Destroys the customer matching :id.</summary>
    public Task<OmiseResponse<Customer>> DeleteAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
