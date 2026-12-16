using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Receipt
{
    /// <summary>The string receipt.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The receipt identifier matching /rcpt(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) receipt.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current receipt object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("adjustment_transaction")]
    public Transaction? AdjustmentTransaction { get; set; }

    /// <summary>Omise charge fee in the smallest currency unit.</summary>
    [JsonProperty("charge_fee")]
    public long? ChargeFee { get; set; }

    /// <summary>Omise address.</summary>
    [JsonProperty("company_address")]
    public string? CompanyAddress { get; set; }

    /// <summary>Omise company name.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>Omise tax ID.</summary>
    [JsonProperty("company_tax_id")]
    public string? CompanyTaxId { get; set; }

    /// <summary>UTC datetime of receipt creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Whether this is a negative (true) or positive (false) fee.</summary>
    [JsonProperty("credit_note")]
    public bool? CreditNote { get; set; }

    /// <summary>Currency for receipt as three-letter ISO 4217 code.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Customer address.</summary>
    [JsonProperty("customer_address")]
    public string? CustomerAddress { get; set; }

    /// <summary>Customer email.</summary>
    [JsonProperty("customer_email")]
    public string? CustomerEmail { get; set; }

    /// <summary>Customer name.</summary>
    [JsonProperty("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>Customer statement name.</summary>
    [JsonProperty("customer_statement_name")]
    public string? CustomerStatementName { get; set; }

    /// <summary>Customer tax ID.</summary>
    [JsonProperty("customer_tax_id")]
    public string? CustomerTaxId { get; set; }

    /// <summary>Date of receipt issue in ISO 8601 format.</summary>
    [JsonProperty("issued_on")]
    public string? IssuedOn { get; set; }

    /// <summary>Receipt number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Result of charge_fee minus voided_fee plus transfer_fee.</summary>
    [JsonProperty("subtotal")]
    public long? Subtotal { get; set; }

    /// <summary>Result of subtotal plus vat minus wht.</summary>
    [JsonProperty("total")]
    public long? Total { get; set; }

    /// <summary>The value of the transaction after excluding the ones that are voided.</summary>
    [JsonProperty("transaction_fee")]
    public long? TransactionFee { get; set; }

    /// <summary>Transfer fee in smallest currency unit.</summary>
    [JsonProperty("transfer_fee")]
    public long? TransferFee { get; set; }

    /// <summary>Value-Added Tax (VAT) of subtotal.</summary>
    [JsonProperty("vat")]
    public long? Vat { get; set; }

    /// <summary>Voided fee in smallest currency unit.</summary>
    [JsonProperty("voided_fee")]
    public long? VoidedFee { get; set; }

    /// <summary>Withholding Tax (WHT) of subtotal.</summary>
    [JsonProperty("wht")]
    public long? Wht { get; set; }
}
