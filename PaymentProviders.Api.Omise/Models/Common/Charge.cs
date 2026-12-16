using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Charge
{
    /// <summary>The string charge.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The charge identifier matching /chrg(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) charge.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current charge object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Reference number for the charge initiated by the customer. This information is sent as part of the settlement report to Visa and Master Card.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Charge amount in smallest unit of charge currency.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Approval code</summary>
    [JsonProperty("approval_code")]
    public string? ApprovalCode { get; set; }

    /// <summary>Indicates how the cardholder was authenticated. Possible values are PASSKEY and 3DS. Returned only for charges that went through the passkey or 3-D Secure authentication flow.</summary>
    [JsonProperty("authenticated_by")]
    public string? AuthenticatedBy { get; set; }

    /// <summary>Determines the final amount to capture. See parameters for more details.</summary>
    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    /// <summary>URI for payment authorization (e.g. 3-D Secure).</summary>
    [JsonProperty("authorize_uri")]
    public string? AuthorizeUri { get; set; }

    /// <summary>Whether charge has been authorized.</summary>
    [JsonProperty("authorized")]
    public bool? Authorized { get; set; }

    /// <summary>Maximum amount that has been authorized for a specific card charge.</summary>
    [JsonProperty("authorized_amount")]
    public long? AuthorizedAmount { get; set; }

    /// <summary>UTC datetime of charge authorization in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("authorized_at")]
    public string? AuthorizedAt { get; set; }

    /// <summary>Physical location of a merchant terminal.</summary>
    [JsonProperty("branch")]
    public string? Branch { get; set; }

    /// <summary>Whether the charge can be voided or not.</summary>
    [JsonProperty("can_perform_void")]
    public bool? CanPerformVoid { get; set; }

    /// <summary>Whether charge is able to be captured (paid).</summary>
    [JsonProperty("capturable")]
    public bool? Capturable { get; set; }

    /// <summary>Whether charge is set to be automatically captured (paid).</summary>
    [JsonProperty("capture")]
    public bool? Capture { get; set; }

    /// <summary>Captured amount</summary>
    [JsonProperty("captured_amount")]
    public long? CapturedAmount { get; set; }

    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>UTC datetime of charge creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for charge as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Customer associated with charge.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Charge description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Physical hardware linked to a terminal.</summary>
    [JsonProperty("device")]
    public string? Device { get; set; }

    /// <summary>Whether charge is able to be disputed.</summary>
    [JsonProperty("disputable")]
    public bool? Disputable { get; set; }

    [JsonProperty("dispute")]
    public Dispute? Dispute { get; set; }

    /// <summary>Whether charge has expired.</summary>
    [JsonProperty("expired")]
    public bool? Expired { get; set; }

    /// <summary>UTC datetime of actual charge expiration in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("expired_at")]
    public string? ExpiredAt { get; set; }

    /// <summary>UTC datetime of expected charge expiration in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Failure code if status == failed. See testing for possible codes.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>Message describing the failure if status == failed.</summary>
    [JsonProperty("failure_message")]
    public string? FailureMessage { get; set; }

    /// <summary>Omise charge fee.</summary>
    [JsonProperty("fee")]
    public long? Fee { get; set; }

    /// <summary>Value-added Tax (VAT) applied to fee.</summary>
    [JsonProperty("fee_vat")]
    public long? FeeVat { get; set; }

    /// <summary>For multi-currency charges, amount after exchange into account funding currency (funding_currency) specified in the smallest unit of funding_currency. For non-multi-currency charges, amount specified in the smallest unit of currency.</summary>
    [JsonProperty("funding_amount")]
    public long? FundingAmount { get; set; }

    /// <summary>Currency for account as three-letter ISO 4217 code. This is the settlement currency for all charges.</summary>
    [JsonProperty("funding_currency")]
    public string? FundingCurrency { get; set; }

    /// <summary>Interest paid by customer or merchant over the course of an installment term.</summary>
    [JsonProperty("interest")]
    public long? Interest { get; set; }

    /// <summary>Value-added Tax (VAT) applied to interest.</summary>
    [JsonProperty("interest_vat")]
    public long? InterestVat { get; set; }

    /// <summary>IP address provided to Omise at charge creation. It may be IPv4 or IPv6.</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>Link identifier for charge (if any).</summary>
    [JsonProperty("link")]
    public string? Link { get; set; }

    [JsonProperty("linked_account")]
    public Dictionary<string, dynamic>? LinkedAccount { get; set; }

    /// <summary>The error description contains merchant advice on how to treat the declined response.</summary>
    [JsonProperty("merchant_advice")]
    public string? MerchantAdvice { get; set; }

    /// <summary>Numerical representation of the merchant_advice.</summary>
    [JsonProperty("merchant_advice_code")]
    public string? MerchantAdviceCode { get; set; }

    /// <summary>Details of the merchant that owns the charge. Use this information to identify which merchant in a master merchant hierarchy the charge belongs to. Returned only when all of the following conditions are met: The request comes from the Dashboard (session authentication). The request asks for merchant information. The account is a master merchant with Master Merchant System enabled. Not returned for requests authenticated with an API key.</summary>
    [JsonProperty("merchant_info")]
    public Dictionary<string, dynamic>? MerchantInfo { get; set; }

    /// <summary>The name of the sub-merchant who initiated the charge. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>The ID of the sub-merchant who initiated the charge. Note: This field is applicable only if the merchant uses the Payfac solution. To enroll in Payfac, contact Omise Support.</summary>
    [JsonProperty("merchant_uid")]
    public string? MerchantUid { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for charge. The maximum field length is 15.000 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Lists the cardholder fields that 3-D Secure requires but that were missing from the card, such as email, phone_number, and name. Defaults to an empty array ([]). Returned only for 3-D Secure charges in test mode, or in live mode when the 3-D Secure compliance check is enabled for the account.</summary>
    [JsonProperty("missing_3ds_fields")]
    public Dictionary<string, dynamic>? Missing3dsFields { get; set; }

    /// <summary>Indicates whether the charge allows multiple partial captures. If true, the charge can be captured more than once, and captured_amount is the sum of all successful captures.</summary>
    [JsonProperty("multi_capture")]
    public bool? MultiCapture { get; set; }

    /// <summary>funding_amount after fees, interest, and VAT deducted.</summary>
    [JsonProperty("net")]
    public long? Net { get; set; }

    /// <summary>Whether charge has been captured (paid).</summary>
    [JsonProperty("paid")]
    public bool? Paid { get; set; }

    /// <summary>UTC datetime of the charge payment in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("paid_at")]
    public string? PaidAt { get; set; }

    /// <summary>Indicates whether a charge’s type (credit card, QR, Promptpay) is partially refundable.</summary>
    [JsonProperty("partially_refundable")]
    public bool? PartiallyRefundable { get; set; }

    /// <summary>Platform fee object as fixed amount and/or percentage of charge amount.</summary>
    [JsonProperty("platform_fee")]
    public ChargePlatformFee? PlatformFee { get; set; }

    /// <summary>Your idempotency reference ID, sent as ref_id when you create the charge to prevent a retried request from creating a second charge. Omise does not generate this value. Each ref_id can be used only once per account. Returned only if a ref_id was sent.</summary>
    [JsonProperty("ref_id")]
    public string? RefId { get; set; }

    /// <summary>Whether charge is able to be refunded.</summary>
    [JsonProperty("refundable")]
    public bool? Refundable { get; set; }

    /// <summary>Refunded amount in smallest unit of currency.</summary>
    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    [JsonProperty("refunds")]
    public RefundList? Refunds { get; set; }

    /// <summary>URI to which customer is redirected after 3-D Secure card authorization or other redirect-based authorization.</summary>
    [JsonProperty("return_uri")]
    public string? ReturnUri { get; set; }

    /// <summary>Whether charge authorization has been reversed.</summary>
    [JsonProperty("reversed")]
    public bool? Reversed { get; set; }

    /// <summary>UTC datetime of charge authorization reversal in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("reversed_at")]
    public string? ReversedAt { get; set; }

    /// <summary>Whether charge authorization is able to be reversed.</summary>
    [JsonProperty("reversible")]
    public bool? Reversible { get; set; }

    /// <summary>Schedule associated with the charge.</summary>
    [JsonProperty("schedule")]
    public string? Schedule { get; set; }

    [JsonProperty("source")]
    public Source? Source { get; set; }

    /// <summary>Charge status, one of <see cref="Webhooks.OmiseChargeStatuses"/>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Point of sale within a branch.</summary>
    [JsonProperty("terminal")]
    public string? Terminal { get; set; }

    /// <summary>Contains the 3-D Secure authentication details. Returned only for charges authenticated with 3-D Secure, and only when 3-D Secure information is enabled for the account.</summary>
    [JsonProperty("three_ds_info")]
    public Dictionary<string, dynamic>? ThreeDsInfo { get; set; }

    /// <summary>Transaction generated by charge.</summary>
    [JsonProperty("transaction")]
    public string? Transaction { get; set; }

    /// <summary>Transaction fees</summary>
    [JsonProperty("transaction_fees")]
    public ChargeTransactionFees? TransactionFees { get; set; }

    /// <summary>Unmanaged payment information</summary>
    [JsonProperty("unmanaged_payment")]
    public Dictionary<string, dynamic>? UnmanagedPayment { get; set; }

    /// <summary>Whether, in the case of a refund, charge was voided instead. Charges are voided if refund is processed before settlement time.</summary>
    [JsonProperty("voided")]
    public bool? Voided { get; set; }

    /// <summary>Whether merchant absorbs the interest for installment payments; must match value in associated source.</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
