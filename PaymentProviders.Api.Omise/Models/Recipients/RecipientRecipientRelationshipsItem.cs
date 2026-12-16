using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class RecipientRecipientRelationshipsItem
{
    [JsonProperty("document_id")]
    public string? DocumentId { get; set; }

    [JsonProperty("filename")]
    public string? Filename { get; set; }

    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
