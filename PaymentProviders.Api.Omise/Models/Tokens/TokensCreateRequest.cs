using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class TokensCreateRequest
{
    [JsonProperty("card")]
    public TokensCreateRequestCard? Card { get; set; }
}
