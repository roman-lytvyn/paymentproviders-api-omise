using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SchedulesCreateRequestCharge
{
    /// <summary>Amount of each scheduled charge in the smallest unit of its currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Card identifier of the customer to charge</summary>
    [JsonProperty("card")]
    public string? Card { get; set; }

    /// <summary>Currency of each scheduled charge</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Customer identifier to charge</summary>
    [JsonProperty("customer")]
    public string? Customer { get; set; }

    /// <summary>Description of each scheduled charge</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
