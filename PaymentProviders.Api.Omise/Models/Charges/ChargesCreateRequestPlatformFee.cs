using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Platform fee object as fixed amount and/or percentage of charge amount.</summary>
public class ChargesCreateRequestPlatformFee
{
    /// <summary>Fixed platform fee in the smallest unit of the charge currency</summary>
    [JsonProperty("fixed")]
    public long? Fixed { get; set; }

    /// <summary>Platform fee as a percentage of the charge amount</summary>
    [JsonProperty("percentage")]
    public decimal? Percentage { get; set; }
}
