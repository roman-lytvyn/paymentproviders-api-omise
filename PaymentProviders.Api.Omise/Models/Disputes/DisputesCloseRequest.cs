using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class DisputesCloseRequest
{
    /// <summary>The desired dispute closure status. One of won or lost.</summary>
    /// <seealso cref="DisputesCloseRequestStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
