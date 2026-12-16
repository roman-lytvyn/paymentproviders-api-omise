using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class AccountUpdateApiVersionRequest
{
    /// <summary>The API version to use for the account, as a date such as 2019-05-29</summary>
    [JsonProperty("api_version")]
    public string? ApiVersion { get; set; }
}
