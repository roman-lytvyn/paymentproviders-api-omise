using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Dispute
{
    /// <summary>The string dispute.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The dispute identifier matching /dspt(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) dispute.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current dispute object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Message added to dispute providing additional context for administrator.</summary>
    [JsonProperty("admin_message")]
    public string? AdminMessage { get; set; }

    /// <summary>Dispute amount in smallest unit of dispute currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Charge identifier associated with the dispute.</summary>
    [JsonProperty("charge")]
    public string? Charge { get; set; }

    /// <summary>UTC datetime of dispute closure (i.e. status changed to won or lost) of the dispute in ISO 8601 format.</summary>
    [JsonProperty("closed_at")]
    public string? ClosedAt { get; set; }

    /// <summary>UTC datetime of dispute creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for dispute as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("documents")]
    public DocumentList? Documents { get; set; }

    /// <summary>For multi-currency charges, amount after exchange into account funding currency (funding_currency) specified in the smallest unit of funding_currency. For non-multi-currency charges, amount specified in the smallest unit of currency.</summary>
    [JsonProperty("funding_amount")]
    public long? FundingAmount { get; set; }

    /// <summary>Currency for account as three-letter ISO 4217 code. This is the settlement currency for all charges.</summary>
    [JsonProperty("funding_currency")]
    public string? FundingCurrency { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("merchant_info")]
    public Dictionary<string, dynamic>? MerchantInfo { get; set; }

    /// <summary>The name of the sub-merchant who initiated the dispute. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>The ID of the sub-merchant who initiated the dispute. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support</summary>
    [JsonProperty("merchant_uid")]
    public string? MerchantUid { get; set; }

    /// <summary>Explanation for dispute.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for dispute.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Dispute reason code.</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>Dispute message associated with the dispute reason code.</summary>
    [JsonProperty("reason_message")]
    public string? ReasonMessage { get; set; }

    /// <summary>The dispute status. One of open, pending, won or lost. (note: won and lost disputes are retrievable using the /disputes/closed endpoint).</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Transactions associated with dispute.</summary>
    [JsonProperty("transactions")]
    public List<DisputeTransactionsItem>? Transactions { get; set; }
}
