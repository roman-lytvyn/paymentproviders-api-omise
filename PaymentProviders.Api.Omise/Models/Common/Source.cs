using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Source
{
    /// <summary>The string source</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The source identifier matching /src(_test)?_[0-9a-z]+/</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) source</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current source object</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>The entity that absorbs interest for installment payments. One of the customer, merchant, or brand (type=installment_*)</summary>
    [JsonProperty("absorption_type")]
    public string? AbsorptionType { get; set; }

    /// <summary>Source amount in smallest unit of source currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Bank (type=fpx)</summary>
    [JsonProperty("bank")]
    public string? Bank { get; set; }

    /// <summary>Barcode number (type=barcode_alipay)</summary>
    [JsonProperty("barcode")]
    public string? Barcode { get; set; }

    /// <summary>Billing address. See source creation parameters for more details.</summary>
    [JsonProperty("billing")]
    public Dictionary<string, dynamic>? Billing { get; set; }

    /// <summary>Status of charge created using this source (if any). Value is one of allowed charge.status values or, no charge has been created, unknown</summary>
    [JsonProperty("charge_status")]
    public string? ChargeStatus { get; set; }

    /// <summary>UTC datetime of source creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ)</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency for source as three-letter ISO 4217 code</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Discounts (type=qr_code_upi)</summary>
    [JsonProperty("discounts")]
    public List<string>? Discounts { get; set; }

    /// <summary>Payer email address (type=econtext,fpx)</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The payment flow that payers need to go through to complete the payment. One of redirect, offline, or app_redirect: redirect: payer must be redirected to external website (charge.authorize_uri) to complete payment. offline: payer will receive payment information to complete payment offline (charge.source.references). app_redirect: payer must be redirected to an app (charge.authorize_uri) to complete payment.</summary>
    [JsonProperty("flow")]
    public string? Flow { get; set; }

    /// <summary>Installment term in months. See installments for allowed values (type=installment_*)</summary>
    [JsonProperty("installment_term")]
    public long? InstallmentTerm { get; set; }

    /// <summary>IP address provided to Omise at source creation. It may be IPv4 or IPv6.</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>(Optional) Information about items included in the order. An array of objects with the following attributes: amount (integer) (optional, but conditionally required) Selling price of the item in the smallest unit of currency (type=atome) sku (string) (optional, but conditionally required) SKU/product ID of the item (type=atome, installment_ktc, installment_wlb_ktc, installment_wlb_bay, installment_wlb_first_choice) name (string) (optional, but conditionally required) Name of the item (type=atome) quantity (integer) (optional, but conditionally required) Quantity of the item (type=atome) category (string) (optional, but conditionally required) Category of the item (type=installment_bbl, installment_wlb_bbl, installment_wlb_bay, installment_wlb_first_choice) brand (string) (optional) Brand of the item item_uri (string) (optional) URI of the item image_uri (string) (optional) Image URI of the item</summary>
    [JsonProperty("items")]
    public List<string>? Items { get; set; }

    /// <summary>Payer phone number (type=econtext,truemoney)</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>Payer name (type=econtext)</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Payer phone number (type=econtext,truemoney)</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Platform from which payer is making a payment. One of WEB, IOS, or ANDROID.</summary>
    [JsonProperty("platform_type")]
    public string? PlatformType { get; set; }

    /// <summary>(Optional, but conditionally required) The code that grants access to special offers or discounts provided by the service provider. The following payment methods support this code: truemoney_jumpapp truemoney_qr installment_bbl installment_wlb_bbl installment_wlb_bay installment_wlb_first_choice</summary>
    [JsonProperty("promotion_code")]
    public string? PromotionCode { get; set; }

    /// <summary>Denotes the transaction references for payments made. The following payment methods return transaction references: duitnow_obw duitnow_qr fpx grabpay maybank_qr mobile_banking_bay mobile_banking_bbl mobile_banking_kbank mobile_banking_ktb mobile_banking_ocbc mobile_banking_scb paynow promptpay shopeepay shopeepay_jumpapp truemoney_jumpapp truemoney_qr touch_n_go This object returns null for all other payment providers.</summary>
    [JsonProperty("provider_references")]
    public Dictionary<string, dynamic>? ProviderReferences { get; set; }

    /// <summary>A configuration object that customizes the format and appearance of the response QR code (type=promptpay) image_type (string) The image format for the QR code. Supported formats: jpeg, png, and svg.</summary>
    [JsonProperty("qr_settings")]
    public Dictionary<string, dynamic>? QrSettings { get; set; }

    /// <summary>Receipt amount (type=qr_code_upi)</summary>
    [JsonProperty("receipt_amount")]
    public long? ReceiptAmount { get; set; }

    /// <summary>Reference information about the payment (type=bill_payment_tesco_lotus,econtext,barcode_alipay)</summary>
    [JsonProperty("references")]
    public Dictionary<string, dynamic>? References { get; set; }

    [JsonProperty("scannable_code")]
    public Dictionary<string, dynamic>? ScannableCode { get; set; }

    /// <summary>Shipping address. See source creation parameters for more details.</summary>
    [JsonProperty("shipping")]
    public Dictionary<string, dynamic>? Shipping { get; set; }

    /// <summary>Store ID for payment source (type=barcode_alipay)</summary>
    [JsonProperty("store_id")]
    public string? StoreId { get; set; }

    /// <summary>Store name for payment source (type=barcode_alipay)</summary>
    [JsonProperty("store_name")]
    public string? StoreName { get; set; }

    /// <summary>(Optional, but conditionally required) Supplier ID is used along with the zero_interest_installments parameters. When the zero_interest_installments is set to true and the supplier ID is provided, the brand pays interest. The following payment methods support the new parameter: installment_ktc installment_wlb_ktc installment_bbl installment_wlb_bbl installment_wlb_bay installment_wlb_first_choice</summary>
    [JsonProperty("supplier_id")]
    public string? SupplierId { get; set; }

    /// <summary>Terminal ID for payment source (type=barcode_alipay)</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>Payment source type</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Whether merchant absorbs the interest for installment payments; must match value in associated charge (type=installment_*)</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
