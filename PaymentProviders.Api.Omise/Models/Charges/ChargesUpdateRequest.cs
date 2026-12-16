using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class ChargesUpdateRequest
{
    /// <summary>Charge description. Supplying information about a purchase (e.g., number of items, type of items, date of delivery) helps Omise better conduct fraud analysis.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for charge. The maximum field length is 15.000 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }
}
