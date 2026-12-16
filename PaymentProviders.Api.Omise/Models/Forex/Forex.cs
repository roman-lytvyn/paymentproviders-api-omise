using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Forex
{
    /// <summary>The string forex.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>Whether this is a live (true) or test (false) forex object.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current forex object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Base currency for rate request as three-letter ISO 4217 code.</summary>
    [JsonProperty("base")]
    public string? Base { get; set; }

    /// <summary>Quote currency for rate request as three-letter ISO 4217 code. This is the funding currency for account (i.e. for Thailand, THB)</summary>
    [JsonProperty("quote")]
    public string? Quote { get; set; }

    /// <summary>Current exchange rate for currency pair.</summary>
    [JsonProperty("rate")]
    public decimal? Rate { get; set; }
}
