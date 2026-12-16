using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Destination bank account for transfer.</summary>
public class RecipientsCreateRequestBankAccount
{
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
