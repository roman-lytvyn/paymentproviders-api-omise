using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Refund
{
    /// <summary>The string refund.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The refund identifier matching /rfnd(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) refund.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current refund object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Reference number for the refund initiated by the merchant. This information is sent as part of the settlement report to Visa and Master Card.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Refund amount in smallest unit of charge currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The reference number for approved transactions by issuer banks. This code helps merchants easily investigate issues with banks.</summary>
    [JsonProperty("approval_code")]
    public string? ApprovalCode { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("capture")]
    public string? Capture { get; set; }

    /// <summary>Charge identifier associated with this refund.</summary>
    [JsonProperty("charge")]
    public string? Charge { get; set; }

    /// <summary>UTC datetime of refund creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for refund as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>For refunds of multi-currency charges, amount after exchange into account funding currency (funding_currency) specified in the smallest unit of funding_currency. For refunds of non-multi-currency charges, amount specified in the smallest unit of currency.</summary>
    [JsonProperty("funding_amount")]
    public long? FundingAmount { get; set; }

    /// <summary>Currency for account as three-letter ISO 4217 code. This is the settlement currency for all charges.</summary>
    [JsonProperty("funding_currency")]
    public string? FundingCurrency { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("merchant_info")]
    public Dictionary<string, dynamic>? MerchantInfo { get; set; }

    /// <summary>The name of the sub-merchant who initiated the refund. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>The ID of the sub-merchant who initiated the refund. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_uid")]
    public string? MerchantUid { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for refund. The maximum field length is 15.000 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>(Optional) The refund reason, recorded to document the customer's request. Accepts a free-text string of up to 255 characters. If the value exceeds 255 characters, Omise truncates it to 255 characters without returning an error.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("ref_id")]
    public string? RefId { get; set; }

    /// <summary>Status of the refund.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Original charge point of sale within a branch.</summary>
    [JsonProperty("terminal")]
    public string? Terminal { get; set; }

    /// <summary>Transaction identifier associated with this refund.</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Whether refunded charge was voided instead. Charges are voided if refund is processed before settlement time.</summary>
    [JsonProperty("voided")]
    public bool? Voided { get; set; }
}
