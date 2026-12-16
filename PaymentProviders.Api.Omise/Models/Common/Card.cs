using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Card
{
    /// <summary>The string card.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The card identifier matching /card(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) card.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current card object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Card bank name. Note: derived from issuer identification number (IIN); may not be accurate.</summary>
    [JsonProperty("bank")]
    public string? Bank { get; set; }

    /// <summary>Card brand (e.g. Visa, Mastercard).</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Billing address city.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Billing address country as two-letter ISO 3166 code. Note: if not supplied at token creation, value derived from issuer identification number (IIN) so may not be accurate.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>UTC datetime of card creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Whether card is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>Card expiration month (M or MM).</summary>
    [JsonProperty("expiration_month")]
    public long? ExpirationMonth { get; set; }

    /// <summary>Card expiration year (YYYY).</summary>
    [JsonProperty("expiration_year")]
    public long? ExpirationYear { get; set; }

    /// <summary>Type of credit card financing. Supported values are: Credit Debit Prepaid Charge Deferred Debit Loan Unknown Empty field Note: The value is derived from the issuer identification number (IIN) and may not be accurate.</summary>
    [JsonProperty("financing")]
    public string? Financing { get; set; }

    /// <summary>Unique card-based fingerprint. Allows detection of identical cards.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>First six (6) digits of card number. Value will be present only for specific merchants based on additional security/business assessments.</summary>
    [JsonProperty("first_digits")]
    public string? FirstDigits { get; set; }

    /// <summary>Last four (4) digits of card number.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>Card owner name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Phone number associated with the cardholder. Submit in international format with the country calling code prefixed with + (e.g., +66811234567 for a Thai mobile number). Omitting the + prefix is accepted but not recommended.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Card postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>Whether card passed pre-authorization. A card may fail pre-authorization for several reasons including, but not limited to, having an invalid security_code. As of 1 April 2020, this attribute only returns true regardless of the actual pre-authorization result.</summary>
    [JsonProperty("security_code_check")]
    public bool? SecurityCodeCheck { get; set; }

    /// <summary>Billing address state.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Billing address street #1.</summary>
    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    /// <summary>Billing address street #2.</summary>
    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    /// <summary>The method by which a card is tokenized. The possible values are: googlepay (when tokenized by Google Pay null (when tokenized by Omise). This is the default value.</summary>
    [JsonProperty("tokenization_method")]
    public string? TokenizationMethod { get; set; }
}
