using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class LinksCreateRequest
{
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("multiple")]
    public bool? Multiple { get; set; }
}
