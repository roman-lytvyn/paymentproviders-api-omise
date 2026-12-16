using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseTransactionsApi
{
    [Get("/transactions")]
    Task<ApiResponse<TransactionList>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/transactions/{id}")]
    Task<ApiResponse<Transaction>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
