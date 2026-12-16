using System.Collections.Generic;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Optional query parameters of <c>Links.ListAsync</c>.</summary>
public class LinksListOptions
{
    /// <summary>Earliest UTC datetime for returned records in ISO 8601 format</summary>
    public string? From { get; set; }

    /// <summary>Latest UTC datetime for returned records in ISO 8601 format</summary>
    public string? To { get; set; }

    /// <summary>Offset of the first record returned</summary>
    public long? Offset { get; set; }

    /// <summary>Number of records returned</summary>
    public long? Limit { get; set; }

    /// <summary>Order of records returned</summary>
    /// <seealso cref="LinksListOrder"/>
    public string? Order { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        OmiseQuery.From(null)
            .Add("from", From)
            .Add("to", To)
            .Add("offset", Offset)
            .Add("limit", Limit)
            .Add("order", Order)
            .Values;
}
