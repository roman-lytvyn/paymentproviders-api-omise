using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class TokensCreateRequestCard
{
    /// <summary>Card expiration month (M or MM).</summary>
    [JsonProperty("expiration_month")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Card expiration year (YY or YYYY).</summary>
    [JsonProperty("expiration_year")]
    public long? ExpirationYear { get; set; }

    /// <summary>Card owner name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Card number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Billing address city. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Billing address country as two-letter ISO 3166 code. Note: if not supplied at token creation, value derived from issuer identification number (IIN) so may not be accurate. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Phone number associated with the cardholder. Submit in international format with the country calling code prefixed with + (e.g., +66811234567 for a Thai mobile number). Omitting the + prefix is accepted but not recommended.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Card postal code. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>Card security code (CVV, CVC, etc). Printed on the back.</summary>
    [JsonProperty("security_code")]
    public string? SecurityCode { get; set; }

    /// <summary>Billing address state. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Billing address street #1. Supplying the cardholder's billing address improves your authorization rate for US, UK, and Canadian cardholders.</summary>
    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    /// <summary>Billing address street #2.</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }
}
