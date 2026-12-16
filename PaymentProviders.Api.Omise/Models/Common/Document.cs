using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Document
{
    /// <summary>The string document.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The document identifier matching /docu(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) document.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current document object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>UTC datetime of document creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Whether document is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>URI of document for download.</summary>
    [JsonProperty("download_uri")]
    public string? DownloadUri { get; set; }

    /// <summary>Original filename of uploaded document.</summary>
    [JsonProperty("filename")]
    public string? Filename { get; set; }

    /// <summary>Document kind</summary>
    [JsonProperty("kind")]
    public string? Kind { get; set; }
}
