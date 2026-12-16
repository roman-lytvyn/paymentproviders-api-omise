using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class ScheduledTransfer
{
    /// <summary>The string scheduled_transfer.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The scheduled transfer identifier matching /rtrf(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) scheduled transfer.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>Scheduled transfer amount in smallest unit of transfer currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>UTC datetime of scheduled transfer creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for scheduled transfer as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>(Read-only) Whether the schedule uses real-time payout routing (true) or not (false). Omise sets this from the account's payout configuration. Do not send this field when creating a schedule.</summary>
    [JsonProperty("is_realtime_payout")]
    public bool? IsRealtimePayout { get; set; }

    /// <summary>Percentage of balance to transfer.</summary>
    [JsonProperty("percentage_of_balance")]
    public decimal? PercentageOfBalance { get; set; }

    /// <summary>Identifier for recipient of scheduled transfer.</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }
}
