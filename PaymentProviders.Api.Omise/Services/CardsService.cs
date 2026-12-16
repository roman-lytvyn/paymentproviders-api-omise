using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class CardsService
{
    private readonly OmiseTransport _transport;

    internal CardsService(OmiseTransport transport) => _transport = transport;

    /// <summary>Retrieve a card. Returns the card matching :card_id belonging to customer matching :id.</summary>
    public Task<OmiseResponse<Card>> GetAsync(string id, string cardId, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Get(id, cardId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a card. Updates the card matching :card_id belonging to customer matching :id.</summary>
    public Task<OmiseResponse<Card>> UpdateAsync(string id, string cardId, CardsUpdateRequest? request = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Update(id, cardId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a card. Destroys the card matching :card_id belonging to customer matching :id.</summary>
    public Task<OmiseResponse<Card>> DeleteAsync(string id, string cardId, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Delete(id, cardId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List cards. Returns a list of cards belonging to customer matching :id.</summary>
    public Task<OmiseResponse<CardList>> ListAsync(string id, CardsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.List(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
