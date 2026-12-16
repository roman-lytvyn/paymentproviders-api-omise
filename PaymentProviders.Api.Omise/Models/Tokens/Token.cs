using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Token
{
    /// <summary>The string token.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The token identifier matching /tokn(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) token.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current token object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>Status of charge created using this token (if any). Value is one of allowed charge.status values or, no charge has been created, unknown.</summary>
    [JsonProperty("charge_status")]
    public string? ChargeStatus { get; set; }

    /// <summary>UTC datetime of token creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Whether token has been used. Tokens can be used only once either to make a charge or to associate as a new card on a customer.</summary>
    [JsonProperty("used")]
    public bool? Used { get; set; }
}
