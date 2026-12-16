using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class CapabilityPaymentMethodsItem
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    [JsonProperty("card_brands")]
    public List<string>? CardBrands { get; set; }

    [JsonProperty("installment_terms")]
    public List<long>? InstallmentTerms { get; set; }

    [JsonProperty("banks")]
    public List<string>? Banks { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
