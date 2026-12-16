using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class CustomersUpdateRequest
{
    /// <summary>An unused token identifier to add as a new card to the customer.</summary>
    [JsonProperty("card")]
    public string? Card { get; set; }

    /// <summary>Identifier of the default card for creating charges.</summary>
    [JsonProperty("default_card")]
    public string? DefaultCard { get; set; }

    /// <summary>Description for a customer. Supplying any additional details about the customer helps Omise conduct fraud analysis better.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Email address for the customer. Supplying the customer's email address helps Omise conduct fraud analysis better.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The account that is linked for direct debit.</summary>
    [JsonProperty("linked_account")]
    public string? LinkedAccount { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for a customer. The maximum field length is 2,698 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }
}
