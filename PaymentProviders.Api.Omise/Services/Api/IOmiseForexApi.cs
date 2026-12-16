using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseForexApi
{
    [Get("/forex/{currency}")]
    Task<ApiResponse<Forex>> Get(string currency, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
