using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SourcesCreateRequest
{
    /// <summary>Source amount in smallest unit of source currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency for source as three-letter ISO 4217 code</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Payment source type</summary>
    /// <seealso cref="SourcesCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Bank (type=fpx)</summary>
    [JsonProperty("bank")]
    public string? Bank { get; set; }

    /// <summary>Barcode number (type=barcode_alipay)</summary>
    [JsonProperty("barcode")]
    public string? Barcode { get; set; }

    [JsonProperty("billing")]
    public SourcesCreateRequestBilling? Billing { get; set; }

    /// <summary>Payer email address (type=econtext,fpx)</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Installment term in months. See installments for allowed values (type=installment_*)</summary>
    [JsonProperty("installment_term")]
    public long? InstallmentTerm { get; set; }

    /// <summary>IP address provided to Omise at source creation. It may be IPv4 or IPv6.</summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    [JsonProperty("items")]
    public List<SourcesCreateRequestItemsItem>? Items { get; set; }

    /// <summary>Payer phone number (type=econtext,truemoney)</summary>
    [JsonProperty("mobile_number")]
    public string? MobileNumber { get; set; }

    /// <summary>Payer name (type=econtext)</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Platform from which payer is making a payment. One of WEB, IOS, or ANDROID: WEB(default): payer is making the payment from website. IOS: payer is making the payment from iOS device. ANDROID: payer is making the payment from ANDROID device. The following payment methods support platform_type: alipay_cn alipay_hk dana gcash kakaopay touch_n_go</summary>
    [JsonProperty("platform_type")]
    public string? PlatformType { get; set; }

    /// <summary>(Optional, but conditionally required) The code that grants access to special offers or discounts provided by the service provider. The following payment methods support this code: truemoney_jumpapp truemoney_qr installment_bbl installment_wlb_bbl installment_wlb_bay installment_wlb_first_choice</summary>
    [JsonProperty("promotion_code")]
    public string? PromotionCode { get; set; }

    [JsonProperty("qr_settings")]
    public SourcesCreateRequestQrSettings? QrSettings { get; set; }

    [JsonProperty("shipping")]
    public SourcesCreateRequestShipping? Shipping { get; set; }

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

    /// <summary>Whether merchant absorbs the interest for installment payments; must match value in associated charge (type=installment_*)</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
