using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Object associated with the triggered event.</summary>
public class EventData
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    [JsonProperty("authorized_amount")]
    public long? AuthorizedAmount { get; set; }

    [JsonProperty("captured_amount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("net")]
    public long? Net { get; set; }

    [JsonProperty("fee")]
    public long? Fee { get; set; }

    [JsonProperty("fee_vat")]
    public long? FeeVat { get; set; }

    [JsonProperty("interest")]
    public long? Interest { get; set; }

    [JsonProperty("interest_vat")]
    public long? InterestVat { get; set; }

    [JsonProperty("funding_amount")]
    public long? FundingAmount { get; set; }

    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("transaction_fees")]
    public EventDataTransactionFees? TransactionFees { get; set; }

    [JsonProperty("platform_fee")]
    public EventDataPlatformFee? PlatformFee { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("funding_currency")]
    public string? FundingCurrency { get; set; }

    [JsonProperty("ip")]
    public string? Ip { get; set; }

    [JsonProperty("refunds")]
    public EventDataRefunds? Refunds { get; set; }

    [JsonProperty("link")]
    public string? Link { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("metadata")]
    public EventDataMetadata? Metadata { get; set; }

    [JsonProperty("card")]
    public EventDataCard? Card { get; set; }

    [JsonProperty("source")]
    public Source? Source { get; set; }

    [JsonProperty("schedule")]
    public string? Schedule { get; set; }

    [JsonProperty("customer")]
    public string? Customer { get; set; }

    [JsonProperty("dispute")]
    public string? Dispute { get; set; }

    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    [JsonProperty("failure_message")]
    public string? FailureMessage { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("authorize_uri")]
    public string? AuthorizeUri { get; set; }

    [JsonProperty("return_uri")]
    public string? ReturnUri { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonProperty("expired_at")]
    public string? ExpiredAt { get; set; }

    [JsonProperty("reversed_at")]
    public string? ReversedAt { get; set; }

    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }

    [JsonProperty("branch")]
    public string? Branch { get; set; }

    [JsonProperty("terminal")]
    public string? Terminal { get; set; }

    [JsonProperty("device")]
    public string? Device { get; set; }

    [JsonProperty("authorized")]
    public bool? Authorized { get; set; }

    [JsonProperty("capturable")]
    public bool? Capturable { get; set; }

    [JsonProperty("capture")]
    public bool? Capture { get; set; }

    [JsonProperty("disputable")]
    public bool? Disputable { get; set; }

    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    [JsonProperty("refundable")]
    public bool? Refundable { get; set; }

    [JsonProperty("reversed")]
    public bool? Reversed { get; set; }

    [JsonProperty("reversible")]
    public bool? Reversible { get; set; }

    [JsonProperty("voided")]
    public bool? Voided { get; set; }

    [JsonProperty("paid")]
    public bool? Paid { get; set; }

    [JsonProperty("expired")]
    public bool? Expired { get; set; }
}
