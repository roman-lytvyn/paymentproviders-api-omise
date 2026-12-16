using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Platform fee object as fixed amount and/or percentage of charge amount.</summary>
public class ChargePlatformFee
{
    [JsonProperty("fixed")]
    public string? Fixed { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("percentage")]
    public string? Percentage { get; set; }
}
