using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class TokensService
{
    private readonly OmiseTransport _transport;

    internal TokensService(OmiseTransport transport) => _transport = transport;

    /// <summary>Create a token. Creates and returns a new token. Tokens are single-use only. This endpoint accepts public key authentication only.</summary>
    public Task<OmiseResponse<Token>> CreateAsync(TokensCreateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokensApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a token. Returns the token matching :id. Note: this endpoint accepts only public key authentication.</summary>
    public Task<OmiseResponse<Token>> GetAsync(string id, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TokensApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
