using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class SearchService
{
    private readonly OmiseTransport _transport;

    internal SearchService(OmiseTransport transport) => _transport = transport;

    /// <summary>Search. Searches a scope of data based on input parameters. Note: the pagination mechanism for search results is different from that for lists. Use page and per_page instead of offset and limit.</summary>
    public Task<OmiseResponse<SearchResult>> RunAsync(string scope, SearchRunOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SearchApi.Run(OmiseQuery.From(options?.ToQuery()).Add("scope", scope).Values, _transport.Headers(requestOptions), cancellationToken));
}
