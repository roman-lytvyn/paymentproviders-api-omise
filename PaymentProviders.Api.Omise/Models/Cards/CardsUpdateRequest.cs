using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class CardsUpdateRequest
{
    /// <summary>Billing address city. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Card expiration month (M or MM).</summary>
    [JsonProperty("expiration_month")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Card expiration year (YY or YYYY).</summary>
    [JsonProperty("expiration_year")]
    public long? ExpirationYear { get; set; }

    /// <summary>Card owner name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card postal code. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }
}
