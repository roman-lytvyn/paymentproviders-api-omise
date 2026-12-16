using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class CapabilityLimitsChargeAmount
{
    [JsonProperty("max")]
    public long? Max { get; set; }

    [JsonProperty("min")]
    public long? Min { get; set; }
}
