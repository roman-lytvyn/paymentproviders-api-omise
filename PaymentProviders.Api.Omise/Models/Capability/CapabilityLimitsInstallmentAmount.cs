using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class CapabilityLimitsInstallmentAmount
{
    [JsonProperty("min")]
    public long? Min { get; set; }
}
