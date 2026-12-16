using System.Collections.Generic;
using PaymentProviders.Api.Omise.Transport;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Optional query parameters of <c>Occurrences.ListForScheduleAsync</c>.</summary>
public class OccurrencesListForScheduleOptions
{
    /// <summary>Earliest UTC datetime for returned records in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    public string? From { get; set; }

    /// <summary>Number of records returned.</summary>
    public long? Limit { get; set; }

    /// <summary>Offset of the first record returned (i.e. how many records to skip from the beginning).</summary>
    public long? Offset { get; set; }

    /// <summary>Order of records returned. One of chronological (earliest to latest) or reverse_chronological (latest to earliest).</summary>
    public string? Order { get; set; }

    /// <summary>Latest UTC datetime for returned records in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    public string? To { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        OmiseQuery.From(null)
            .Add("from", From)
            .Add("limit", Limit)
            .Add("offset", Offset)
            .Add("order", Order)
            .Add("to", To)
            .Values;
}
