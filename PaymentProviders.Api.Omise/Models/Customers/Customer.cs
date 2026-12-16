using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Customer
{
    /// <summary>The string customer.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The customer identifier matching /cust(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) customer.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current customer object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("cards")]
    public CardList? Cards { get; set; }

    /// <summary>UTC datetime of customer creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Identifier of default card for creating charges. Initially, value is first card assigned to a customer. If default card is deleted, the latest card added will be set as default. null if no cards.</summary>
    [JsonProperty("default_card")]
    public string? DefaultCard { get; set; }

    /// <summary>Whether customer is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>Customer description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Customer email address. Used when the customer's email is not supplied during token creation.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("linked_accounts")]
    public LinkedAccountList? LinkedAccounts { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for a customer. The maximum field length is 2,698 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }
}
