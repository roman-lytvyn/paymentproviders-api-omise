using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Capability
{
    /// <summary>The string capability.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>API path to retrieve the current capability object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Banks supported for transfer recipients.</summary>
    [JsonProperty("banks")]
    public List<string>? Banks { get; set; }

    /// <summary>Country in which account is registered as two-letter ISO 3166 code.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Defines the min/max charge amount as well as the installment amount that merchants can process.</summary>
    [JsonProperty("limits")]
    public CapabilityLimits? Limits { get; set; }

    /// <summary>Available payment methods and allowed values.</summary>
    [JsonProperty("payment_methods")]
    public List<CapabilityPaymentMethodsItem>? PaymentMethods { get; set; }

    /// <summary>Lists the methods of card tokenization. The methods at present are: googlepay - card tokenized by GooglePay null - tokenized by Omise applepay - card tokenized by ApplePay</summary>
    [JsonProperty("tokenization_methods")]
    public List<string>? TokenizationMethods { get; set; }

    /// <summary>Whether merchant absorbs interest for installment payments.</summary>
    [JsonProperty("zero_interest_installments")]
    public bool? ZeroInterestInstallments { get; set; }
}
