using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Balance
{
    /// <summary>The string balance.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>Whether this is a live (true) or test (false) balance.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current balance object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>The account balance at a certain time. For example, if the balance is 1000, with the at field as 12PM, it indicates that the balance at 12PM is 1000.</summary>
    [JsonProperty("at")]
    public string? At { get; set; }

    /// <summary>UTC datetime of balance creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for balance as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("on_hold")]
    public long? OnHold { get; set; }

    /// <summary>Amount reserved.</summary>
    [JsonProperty("reserve")]
    public long? Reserve { get; set; }

    /// <summary>Total balance after deducted fees.</summary>
    [JsonProperty("total")]
    public long? Total { get; set; }

    /// <summary>Amount available to be transferred.</summary>
    [JsonProperty("transferable")]
    public long? Transferable { get; set; }
}
