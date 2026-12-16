using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class TransfersCreateRequest
{
    /// <summary>Amount for transfer in smallest currency unit. Use the Balance API to ensure this value is less than or equal to the transferable (available) balance. Default: transferable balance amount.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Whether the transfer will avoid retrying in the case of failure: true if the transfer will not be retried, false if it will be retried. Default: false.</summary>
    [JsonProperty("fail_fast")]
    public bool? FailFast { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for transfer.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Recipient identifier to which transfer was sent. Default: account default recipient identifier</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }

    /// <summary>Split transfer</summary>
    [JsonProperty("split_transfer")]
    public bool? SplitTransfer { get; set; }
}
