using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class CapabilityService
{
    private readonly OmiseTransport _transport;

    internal CapabilityService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve account capabilities. Returns information about the account capabilities. Note: this verb accepts public key authentication only.</summary>
    public Task<OmiseResponse<Capability>> GetAsync(OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapabilityApi.Get(_transport.Headers(requestOptions), cancellationToken));
}
