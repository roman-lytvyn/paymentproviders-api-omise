using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseRefundsApi
{
    [Get("/charges/{id}/refunds")]
    Task<ApiResponse<RefundList>> ListForCharge(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/refunds")]
    Task<ApiResponse<Refund>> Create(string id, [Body] RefundsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/refunds")]
    Task<ApiResponse<RefundList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/charges/{id}/refunds/{refundId}")]
    Task<ApiResponse<Refund>> Get(string id, string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
