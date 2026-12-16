using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Link
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("used")]
    public bool? Used { get; set; }

    [JsonProperty("multiple")]
    public bool? Multiple { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("payment_uri")]
    public string? PaymentUri { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("charges")]
    public ChargeList? Charges { get; set; }
}
