using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class EventDataPlatformFee
{
    [JsonProperty("fixed")]
    public string? Fixed { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("percentage")]
    public string? Percentage { get; set; }
}
