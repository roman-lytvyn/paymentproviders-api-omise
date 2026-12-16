using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class EventWebhookDeliveriesItem
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("uri")]
    public string? Uri { get; set; }

    [JsonProperty("status")]
    public long? Status { get; set; }

    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("error")]
    public string? Error { get; set; }

    [JsonProperty("payload")]
    public string? Payload { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
