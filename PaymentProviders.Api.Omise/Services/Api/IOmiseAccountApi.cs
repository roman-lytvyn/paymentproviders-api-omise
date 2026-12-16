using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseAccountApi
{
    [Get("/account")]
    Task<ApiResponse<Account>> Get([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/account")]
    Task<ApiResponse<Account>> Update([Body] AccountUpdateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/account/api_version")]
    Task<ApiResponse<Account>> UpdateApiVersion([Body] AccountUpdateApiVersionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
