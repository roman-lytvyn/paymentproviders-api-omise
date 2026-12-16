using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseCardsApi
{
    [Get("/customers/{id}/cards/{cardId}")]
    Task<ApiResponse<Card>> Get(string id, string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/customers/{id}/cards/{cardId}")]
    Task<ApiResponse<Card>> Update(string id, string cardId, [Body] CardsUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/customers/{id}/cards/{cardId}")]
    Task<ApiResponse<Card>> Delete(string id, string cardId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{id}/cards")]
    Task<ApiResponse<CardList>> List(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
