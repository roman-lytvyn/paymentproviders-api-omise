using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class ChargesCaptureRequest
{
    /// <summary>Denotes the amount in the smallest unit of charge currency to capture. This is the amount processed and transferred from the customer’s account to the merchant’s account using the capture API. The amount may be equal to the authorized amount in case of a final authorization, or may be a part of the authorized amount in case of a pre-authorization. This field is required only for Single Partial Capture.</summary>
    [JsonProperty("capture_amount")]
    public long? CaptureAmount { get; set; }

    /// <summary>Sub Merchant Country Code as two-letter ISO 3166 code (e.g. TH)</summary>
    [JsonProperty("sub_merchant_country")]
    public string? SubMerchantCountry { get; set; }
}
