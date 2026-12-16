using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class ChargesCreateRequest
{
    /// <summary>Amount for charge in smallest currency unit. If charging a source, amount must match amount specified in the source at its creation. Note: To verify card validity without processing a payment, you may submit a charge request of 0 amount. This request will initiate the card's 3D Secure (3DS) validation process. Please note that your account must be configured to support 3DS validation. Contact our support team to enable 3DS functionality for your account.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency for the charge. If charging a source, currency must match currency specified in the source at its creation.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>One of: a. pre_auth: Pre-authorization occurs when the merchant requests initial authorization for an estimated amount, typically when the final transaction amount is unknown or subject to change. This allows the merchant to reserve the maximum potential amount and provides flexibility to decrease the initially authorized amount at a later stage before capturing the payment. Read more about partial capture. b. final_auth: Final authorization occurs when the merchant and customer agree on the final amount of the transaction in advance, and will make no adjustments to the authorized amount. In t</summary>
    /// <seealso cref="ChargesCreateRequestAuthorizationType"/>
    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    /// <summary>Whether charge is set to be automatically captured (paid). Default: true. Valid only for credit/debit card charges, PayPay and Rabbit Line Pay.</summary>
    [JsonProperty("capture")]
    public bool? Capture { get; set; }

    /// <summary>Unused token identifier or card identifier. If a card identifier is passed, you must also pass the identifier of the customer who owns the card under the customer parameter. If a token identifier is passed, the customer parameter must not be present.</summary>
    [JsonProperty("card")]
    public string? Card { get; set; }

    /// <summary>A valid identifier for a customer that has at least one card already associated. By default, the default card of the customer will be used. Required if passing a card identifier in the card parameter. If passing a token identifier in the card parameter, this parameter must not be present. If needed, you can pass the customer as an object for charge creation. See the examples for details.</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Charge description. Supplying information about a purchase (e.g., number of items, type of items, date of delivery) helps Omise better conduct fraud analysis.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>UTC datetime of desired charge expiration in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ). Supported by: atome atome_qr mobile_banking_ktb shopeepay shopeepay_jumpapp promptpay econtext Note: This list is not exhaustive. Please consult the specific payment method to check if this field is supported.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The IP address to attach to the charge. Supplying the customer's actual IP address—it may be IPv4 or IPv6 — helps Omise conduct fraud analysis better.</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>The linked account object for direct debit.</summary>
    [JsonProperty("linked_account")]
    public string? LinkedAccount { get; set; }

    /// <summary>Custom metadata (e.g. {answer: 42}) for charge. The maximum field length is 15.000 characters.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Platform fee object as fixed amount and/or percentage of charge amount.</summary>
    [JsonProperty("platform_fee")]
    public ChargesCreateRequestPlatformFee? PlatformFee { get; set; }

    /// <summary>Your idempotency reference ID, sent as ref_id when you create the charge to prevent a retried request from creating a second charge. Omise does not generate this value. Each ref_id can be used only once per account. Returned only if a ref_id was sent.</summary>
    [JsonProperty("ref_id")]
    public string? RefId { get; set; }

    /// <summary>URI to which customer is redirected after 3-D Secure card authorization or other redirect-based authorization. Required if account is set to use 3-D Secure or any other redirect-based authorization for payment. On payment methods that require opening the external app (e.g. mobile banking app) to authorize the transaction, set the return_uri to a deeplink or applink to be able to open the merchant app. Else, after the card holder completes authorizing the transaction on the external app, the flow redirects to the normal link in the return_uri and opens it on the browser app, and therefore resul</summary>
    [JsonProperty("return_uri")]
    public string? ReturnUri { get; set; }

    /// <summary>Valid source identifier or source object. See Source API for source request parameters. Required if card and customer are not present.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>Sub Merchant Country Code as two-letter ISO 3166 code (e.g. TH)</summary>
    [JsonProperty("sub_merchant_country")]
    public string? SubMerchantCountry { get; set; }

    /// <summary>URLs to which charge notifications are to be sent. This field can contain a maximum of two URLs. Each URL must be secure (HTTPS) and must not be: localhost an IPv4 or IPv6 address a hostname with only numbers All event notifications related to the associated charge and refund (if any) will be delivered to the URLs defined here instead of the default webhook_endpoint from account setting.</summary>
    [JsonProperty("webhook_endpoints")]
    public List<string>? WebhookEndpoints { get; set; }

    /// <summary>Whether merchant absorbs the interest for installment payments; must match value in associated source.</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
