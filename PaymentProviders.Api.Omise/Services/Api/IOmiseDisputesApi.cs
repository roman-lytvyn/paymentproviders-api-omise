using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseDisputesApi
{
    [Patch("/disputes/{id}/accept")]
    Task<ApiResponse<Dispute>> Accept(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/disputes/{id}/close")]
    Task<ApiResponse<Dispute>> Close(string id, [Body] DisputesCloseRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/closed")]
    Task<ApiResponse<DisputeList>> ListClosed([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/disputes")]
    Task<ApiResponse<Dispute>> CreateForCharge(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes")]
    Task<ApiResponse<DisputeList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/open")]
    Task<ApiResponse<DisputeList>> ListOpen([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/pending")]
    Task<ApiResponse<DisputeList>> ListPending([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/{id}")]
    Task<ApiResponse<Dispute>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/disputes/{id}")]
    Task<ApiResponse<Dispute>> Update(string id, [Body] DisputesUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
