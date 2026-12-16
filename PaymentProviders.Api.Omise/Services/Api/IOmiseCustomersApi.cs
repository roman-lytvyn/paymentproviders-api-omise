using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseCustomersApi
{
    [Get("/customers")]
    Task<ApiResponse<CustomerList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/customers")]
    Task<ApiResponse<Customer>> Create([Body] CustomersCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/customers/{id}")]
    Task<ApiResponse<Customer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/customers/{id}")]
    Task<ApiResponse<Customer>> Update(string id, [Body] CustomersUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/customers/{id}")]
    Task<ApiResponse<Customer>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
