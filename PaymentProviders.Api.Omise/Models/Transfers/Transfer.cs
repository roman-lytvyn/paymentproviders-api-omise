using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Transfer
{
    /// <summary>The string transfer</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The transfer identifier matching /trsf(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) transfer.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current transfer object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Transfer amount in smallest unit of transfer currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Timestamp when the transfer balance was put on hold.</summary>
    [JsonProperty("balance_hold_at")]
    public string? BalanceHoldAt { get; set; }

    [JsonProperty("bank_account")]
    public BankAccount? BankAccount { get; set; }

    /// <summary>UTC datetime of transfer creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Display name of the transfer creator.</summary>
    [JsonProperty("creator_display_name")]
    public string? CreatorDisplayName { get; set; }

    /// <summary>Currency for transfer as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Whether transfer is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>Whether the transfer will avoid retrying in the case of failure: true if the transfer will not be retried, false if it will be retried.</summary>
    [JsonProperty("fail_fast")]
    public bool? FailFast { get; set; }

    /// <summary>Failure code for transfer. One of insufficient_balance, invalid_recipient, transfers_suspended, transfer_deleted, transfer_sent, or transfer_failed.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>Message describing the failure if failure_code exists.</summary>
    [JsonProperty("failure_message")]
    public string? FailureMessage { get; set; }

    /// <summary>Omise transfer fee.</summary>
    [JsonProperty("fee")]
    public long? Fee { get; set; }

    /// <summary>Value-added Tax applied to fee</summary>
    [JsonProperty("fee_vat")]
    public long? FeeVat { get; set; }

    /// <summary>Whether the transfer is managed by an administrator.</summary>
    [JsonProperty("is_admin_managed")]
    public bool? IsAdminManaged { get; set; }

    /// <summary>Details of the merchant that owns the transfer.</summary>
    [JsonProperty("merchant_info")]
    public Dictionary<string, dynamic>? MerchantInfo { get; set; }

    /// <summary>The name of the sub-merchant who initiated the transfer. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>The ID of the sub-merchant who initiated the transfer. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_uid")]
    public string? MerchantUid { get; set; }

    /// <summary>Custom metadata (e.g. {"answer": 42}) for transfer.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Transfer amount - fee (total_fee)</summary>
    [JsonProperty("net")]
    public long? Net { get; set; }

    /// <summary>Whether transfer was paid.</summary>
    [JsonProperty("paid")]
    public bool? Paid { get; set; }

    /// <summary>UTC datetime of the transfer payment in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    /// <summary>Recipient identifier to which transfer was sent.</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }

    /// <summary>Schedule associated with transfer.</summary>
    [JsonProperty("schedule")]
    public string? Schedule { get; set; }

    /// <summary>Whether transfer is able to be sent. For transfer to be marked as sendable, amount must be less than the available amount, recipient must be verified and active, transfer must not have already been sent, and transfers must not be suspended for this account. Transfer may still fail if any of the above requirements are not met at the time of transfer initiation.</summary>
    [JsonProperty("sendable")]
    public bool? Sendable { get; set; }

    /// <summary>Whether transfer was sent.</summary>
    [JsonProperty("sent")]
    public bool? Sent { get; set; }

    /// <summary>UTC datetime of the transfer send event in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("sent_at")]
    public string? SentAt { get; set; }

    /// <summary>Group ID for split transfers.</summary>
    [JsonProperty("split_transfer_group_id")]
    public string? SplitTransferGroupId { get; set; }

    /// <summary>Total fee (fee + fee_vat)</summary>
    [JsonProperty("total_fee")]
    public long? TotalFee { get; set; }

    /// <summary>Transactions related to the transfer.</summary>
    [JsonProperty("transactions")]
    public List<Transaction>? Transactions { get; set; }
}
