using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class SourcesService
{
    private readonly OmiseTransport _transport;

    internal SourcesService(OmiseTransport transport) => _transport = transport;

    /// <summary>Create a source. Creates and returns a new source. Note: this verb accepts both public and secret key authentication. Sources can also be created and charged directly using the Charge API.</summary>
    public Task<OmiseResponse<Source>> CreateAsync(SourcesCreateRequest request, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SourcesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a source. Returns the source matching :id. This verb accepts both secret and public key authentication.</summary>
    public Task<OmiseResponse<Source>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SourcesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
