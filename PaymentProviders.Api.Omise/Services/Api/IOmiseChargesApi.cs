using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseChargesApi
{
    [Post("/charges/{id}/capture")]
    Task<ApiResponse<Charge>> Capture(string id, [Body] ChargesCaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/charges")]
    Task<ApiResponse<ChargeList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges")]
    Task<ApiResponse<Charge>> Create([Body] ChargesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/expire")]
    Task<ApiResponse<Charge>> Expire(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/mark_as_failed")]
    Task<ApiResponse<Charge>> MarkAsFailed(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/mark_as_paid")]
    Task<ApiResponse<Charge>> MarkAsPaid(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/charges/{id}")]
    Task<ApiResponse<Charge>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/charges/{id}")]
    Task<ApiResponse<Charge>> Update(string id, [Body] ChargesUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/charges/{id}/reverse")]
    Task<ApiResponse<Charge>> Reverse(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
