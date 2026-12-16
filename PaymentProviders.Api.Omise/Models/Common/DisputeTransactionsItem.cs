using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class DisputeTransactionsItem
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("direction")]
    public string? Direction { get; set; }

    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("origin")]
    public string? Origin { get; set; }

    [JsonProperty("transferable_at")]
    public string? TransferableAt { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
