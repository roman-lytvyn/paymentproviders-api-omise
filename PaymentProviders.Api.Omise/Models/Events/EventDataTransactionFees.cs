using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class EventDataTransactionFees
{
    [JsonProperty("fee_flat")]
    public string? FeeFlat { get; set; }

    [JsonProperty("fee_rate")]
    public string? FeeRate { get; set; }

    [JsonProperty("vat_rate")]
    public string? VatRate { get; set; }
}
