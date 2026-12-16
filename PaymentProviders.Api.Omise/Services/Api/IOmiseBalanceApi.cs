using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseBalanceApi
{
    [Get("/balance")]
    Task<ApiResponse<Balance>> Get([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
