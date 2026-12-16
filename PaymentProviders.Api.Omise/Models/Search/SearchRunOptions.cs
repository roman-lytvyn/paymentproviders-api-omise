using System.Collections.Generic;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Optional query parameters of <c>Search.RunAsync</c>.</summary>
public class SearchRunOptions
{
    /// <summary>Search filters (see search query and filters).</summary>
    public string? Filters { get; set; }

    /// <summary>Search results order.</summary>
    /// <seealso cref="SearchRunOrder"/>
    public string? Order { get; set; }

    /// <summary>Page for paginated results.</summary>
    public long? Page { get; set; }

    /// <summary>Records per page for paginated results. Default: 30. Maximum: 100.</summary>
    public long? PerPage { get; set; }

    /// <summary>Search query (see search query and filters).</summary>
    public string? Query { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        OmiseQuery.From(null)
            .Add("filters", Filters)
            .Add("order", Order)
            .Add("page", Page)
            .Add("per_page", PerPage)
            .Add("query", Query)
            .Values;
}
