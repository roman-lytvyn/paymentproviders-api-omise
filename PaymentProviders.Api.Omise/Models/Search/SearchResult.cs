using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SearchResult
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("scope")]
    public string? Scope { get; set; }

    [JsonProperty("query")]
    public string? Query { get; set; }

    [JsonProperty("order")]
    public string? Order { get; set; }

    [JsonProperty("filters")]
    public Dictionary<string, dynamic>? Filters { get; set; }

    [JsonProperty("page")]
    public long? Page { get; set; }

    [JsonProperty("per_page")]
    public long? PerPage { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    [JsonProperty("aggregate_level")]
    public long? AggregateLevel { get; set; }

    [JsonProperty("export")]
    public string? Export { get; set; }

    [JsonProperty("data")]
    public List<Dictionary<string, dynamic>>? Data { get; set; }
}
