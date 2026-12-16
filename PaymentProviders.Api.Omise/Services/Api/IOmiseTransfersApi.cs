using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseTransfersApi
{
    [Get("/transfers/{id}")]
    Task<ApiResponse<Transfer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/transfers/{id}")]
    Task<ApiResponse<Transfer>> Callback(string id, [Body] TransfersCallbackRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/transfers/{id}")]
    Task<ApiResponse<Transfer>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transfers")]
    Task<ApiResponse<TransferList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfers")]
    Task<ApiResponse<Transfer>> Create([Body] TransfersCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfers/{id}/mark_as_paid")]
    Task<ApiResponse<Transfer>> MarkAsPaid(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/transfers/{id}/mark_as_sent")]
    Task<ApiResponse<Transfer>> MarkAsSent(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
