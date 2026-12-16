using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class LinkedAccountList
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("from")]
    public string? From { get; set; }

    [JsonProperty("to")]
    public string? To { get; set; }

    [JsonProperty("offset")]
    public long? Offset { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("order")]
    public string? Order { get; set; }

    [JsonProperty("data")]
    public List<Dictionary<string, dynamic>>? Data { get; set; }
}
