using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Recipient
{
    /// <summary>The string recipient.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The recipient identifier matching /recp(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) recipient.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current recipient object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>UTC datetime of the activation of the recipient in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("activated_at")]
    public string? ActivatedAt { get; set; }

    /// <summary>Whether recipient is active.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("bank_account")]
    public BankAccount? BankAccount { get; set; }

    /// <summary>UTC datetime of recipient creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Whether recipient is account default.</summary>
    [JsonProperty("default")]
    public bool? Default { get; set; }

    /// <summary>Whether recipient is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>Recipient description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Recipient email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Recipient verification failure code. One of name_mismatch, account_not_found, bank_not_found, mule_account_match_at_creation, mule_account_match_at_edit, mule_account_match_at_transfer, or unable_to_verify_merchant_recipient_relationship.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for recipient.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Recipient name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Documents linked to the recipient. Each item has a document_id, a filename, and a created_at entity.</summary>
    [JsonProperty("recipient_relationships")]
    public List<RecipientRecipientRelationshipsItem>? RecipientRelationships { get; set; }

    /// <summary>Merchant-recipient relationship. One of Partner, Vendor, Contractor, Employee, or Others. Required when creating a non-default recipient for a Payout Service user on PSP Thailand. Cannot be updated after creation.</summary>
    [JsonProperty("relationship_type")]
    public string? RelationshipType { get; set; }

    /// <summary>Transfer schedule associated with recipient.</summary>
    [JsonProperty("schedule")]
    public string? Schedule { get; set; }

    /// <summary>Recipient tax ID.</summary>
    [JsonProperty("tax_id")]
    public string? TaxId { get; set; }

    /// <summary>Recipient type. One of individual or corporation.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Whether recipient is verified.</summary>
    [JsonProperty("verified")]
    public bool? Verified { get; set; }

    /// <summary>UTC datetime of the verification of the recipient in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("verified_at")]
    public string? VerifiedAt { get; set; }
}
