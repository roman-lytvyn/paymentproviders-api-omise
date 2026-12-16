using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class TransfersCallbackRequest
{
    /// <summary>Failure code for transfer. One of insufficient_balance, invalid_recipient, transfers_suspended, transfer_deleted, transfer_sent, or transfer_failed.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>Message describing the failure if failure_code exists.</summary>
    [JsonProperty("failure_message")]
    public string? FailureMessage { get; set; }

    /// <summary>Success</summary>
    [JsonProperty("success")]
    public bool? Success { get; set; }
}
