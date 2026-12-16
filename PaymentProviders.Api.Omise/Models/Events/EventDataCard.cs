using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class EventDataCard
{
    [JsonProperty("object")]
    public string? Object { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }

    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    [JsonProperty("street1")]
    public string? Street1 { get; set; }

    [JsonProperty("street2")]
    public string? Street2 { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("financing")]
    public string? Financing { get; set; }

    [JsonProperty("bank")]
    public string? Bank { get; set; }

    [JsonProperty("brand")]
    public string? Brand { get; set; }

    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    [JsonProperty("first_digits")]
    public string? FirstDigits { get; set; }

    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("expiration_month")]
    public long? ExpirationMonth { get; set; }

    [JsonProperty("expiration_year")]
    public long? ExpirationYear { get; set; }

    [JsonProperty("security_code_check")]
    public bool? SecurityCodeCheck { get; set; }

    [JsonProperty("tokenization_method")]
    public string? TokenizationMethod { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
