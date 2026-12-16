using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SchedulesCreateRequestTransfer
{
    /// <summary>Amount of each scheduled transfer in the smallest unit of its currency</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>Currency of each scheduled transfer</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Percentage of the balance to transfer</summary>
    [JsonProperty("percentage_of_balance")]
    public decimal? PercentageOfBalance { get; set; }

    /// <summary>Recipient identifier of the scheduled transfer</summary>
    [JsonProperty("recipient")]
    public string? Recipient { get; set; }
}
