using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Transaction
{
    /// <summary>The string transaction.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The transaction identifier matching /trxn(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) transaction.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current transaction object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Transaction amount in smallest unit of transaction currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>UTC datetime of transaction creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for transaction as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>One of credit or debit.</summary>
    [JsonProperty("direction")]
    public string? Direction { get; set; }

    /// <summary>Transaction detail (e.g. charge.captured.net)。</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("merchant_uid")]
    public string? MerchantUid { get; set; }

    /// <summary>Origin for transaction. One of charge, refund, transfer, dispute, or receipt (identifier).</summary>
    [JsonProperty("origin")]
    public string? Origin { get; set; }

    /// <summary>UTC datetime of when transaction amount becomes part of available balance in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ)</summary>
    [JsonProperty("transferable_at")]
    public string? TransferableAt { get; set; }
}
