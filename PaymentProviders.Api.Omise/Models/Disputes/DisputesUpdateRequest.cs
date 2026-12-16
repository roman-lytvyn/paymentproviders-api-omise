using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class DisputesUpdateRequest
{
    /// <summary>Explanation for dispute.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for dispute.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }
}
