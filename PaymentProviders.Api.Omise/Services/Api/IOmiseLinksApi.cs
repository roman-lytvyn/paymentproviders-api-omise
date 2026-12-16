using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseLinksApi
{
    [Get("/links/{id}/charges")]
    Task<ApiResponse<ChargeList>> ListCharges(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/links")]
    Task<ApiResponse<LinkList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/links")]
    Task<ApiResponse<Link>> Create([Body] LinksCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/links/{id}")]
    Task<ApiResponse<Link>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
