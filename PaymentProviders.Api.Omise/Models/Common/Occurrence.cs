using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Occurrence
{
    /// <summary>The string occurrence.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The occurrence identifier matching /occu(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) occurrence.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current occurrence object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>UTC datetime of occurrence creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Explanation for failure if occurrence processing failed.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>UTC datetime of occurrence processing in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("processed_at")]
    public string? ProcessedAt { get; set; }

    /// <summary>Result of occurrence processing. One of charge or transfer (identifier).</summary>
    [JsonProperty("result")]
    public string? Result { get; set; }

    /// <summary>Retry date if occurrence processing failed.</summary>
    [JsonProperty("retry_on")]
    public string? RetryOn { get; set; }

    /// <summary>Schedule to which occurrence belongs.</summary>
    [JsonProperty("schedule")]
    public string? Schedule { get; set; }

    /// <summary>Date on which occurrence was intended to be processed in ISO 8601 format (YYYY-MM-DD).</summary>
    [JsonProperty("scheduled_on")]
    public string? ScheduledOn { get; set; }

    /// <summary>Status of scheduled occurrence. One of skipped, failed or successful.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
