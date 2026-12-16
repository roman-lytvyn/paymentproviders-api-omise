using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class EventDataMetadata
{
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    [JsonProperty("color")]
    public string? Color { get; set; }
}
