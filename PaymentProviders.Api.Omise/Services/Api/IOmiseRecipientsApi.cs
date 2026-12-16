using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseRecipientsApi
{
    [Get("/recipients")]
    Task<ApiResponse<RecipientList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/recipients")]
    Task<ApiResponse<Recipient>> Create([Body] RecipientsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/recipients/{id}")]
    Task<ApiResponse<Recipient>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/recipients/{id}")]
    Task<ApiResponse<Recipient>> Update(string id, [Body] RecipientsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/recipients/{id}")]
    Task<ApiResponse<Recipient>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/recipients/{id}/verify")]
    Task<ApiResponse<Recipient>> Verify(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
