using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class RefundsCreateRequest
{
    /// <summary>Refund amount in smallest unit of charge currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for refund. The maximum field length is 15.000 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>(Optional) The refund reason, recorded to document the customer's request. Accepts a free-text string of up to 255 characters. If the value exceeds 255 characters, Omise truncates it to 255 characters without returning an error.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("ref_id")]
    public string? RefId { get; set; }

    /// <summary>Whether to only process refund as a void, if possible. By default, if refund is requested before charge settlement, it is processed as a void, otherwise it is processed as a normal refund.</summary>
    [JsonProperty("void")]
    public bool? Void { get; set; }
}
