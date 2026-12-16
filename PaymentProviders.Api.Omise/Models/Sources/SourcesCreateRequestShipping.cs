using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SourcesCreateRequestShipping
{
    /// <summary>Address country as two-letter ISO 3166 code</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Address city</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Address postal code</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>Address state</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Address street #1</summary>
    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    /// <summary>Address street #2</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }
}
