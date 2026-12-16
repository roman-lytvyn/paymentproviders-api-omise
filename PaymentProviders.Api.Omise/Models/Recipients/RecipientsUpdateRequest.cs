using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class RecipientsUpdateRequest
{
    /// <summary>Destination bank account for transfer.</summary>
    [JsonProperty("bank_account")]
    public RecipientsUpdateRequestBankAccount? BankAccount { get; set; }

    /// <summary>Recipient description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>(Required for Payout Service users, PSP Thailand) Document IDs from POST /recipients/upload_relationship_document.</summary>
    [JsonProperty("document_ids")]
    public List<string>? DocumentIds { get; set; }

    /// <summary>Recipient email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for recipient.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Recipient name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>(Required for Payout Service users, PSP Thailand) One of: Partner, Vendor, Contractor, Employee, or Others.</summary>
    [JsonProperty("relationship_type")]
    public string? RelationshipType { get; set; }

    /// <summary>Recipient tax ID.</summary>
    [JsonProperty("tax_id")]
    public string? TaxId { get; set; }

    /// <summary>Recipient type.</summary>
    /// <seealso cref="RecipientsUpdateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
