using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class Schedule
{
    /// <summary>The string schedule.</summary>
    [JsonProperty("object")]
    public string? Object { get; set; }

    /// <summary>The schedule identifier matching /schd(_test)?_[0-9a-z]+/.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Whether this is a live (true) or test (false) schedule.</summary>
    [JsonProperty("livemode")]
    public bool? Livemode { get; set; }

    /// <summary>API path to retrieve the current schedule object.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>Whether schedule is status running or expiring.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("charge")]
    public Dictionary<string, dynamic>? Charge { get; set; }

    /// <summary>UTC datetime of schedule creation in ISO 8601 format (YYYY-MM-DDThh:mm:ssZ).</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("creator_display_name")]
    public string? CreatorDisplayName { get; set; }

    /// <summary>Whether schedule is deleted.</summary>
    [JsonProperty("deleted")]
    public bool? Deleted { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("deleted_by")]
    public string? DeletedBy { get; set; }

    /// <summary>End date of schedule in ISO 8601 format.</summary>
    [JsonProperty("end_on")]
    public string? EndOn { get; set; }

    /// <summary>Actual end date of schedule in ISO 8601 format.</summary>
    [JsonProperty("ended_at")]
    public string? EndedAt { get; set; }

    /// <summary>How often schedule should run when applied to period. For example, if set to 3 and period is set to week, schedule should run every 3 weeks.</summary>
    [JsonProperty("every")]
    public long? Every { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("execute_time")]
    public string? ExecuteTime { get; set; }

    /// <summary>Schedule expressed as an English sentence. E.g.: Every 2 months on the 15th, Every 3 days, Every week on monday and friday.</summary>
    [JsonProperty("in_words")]
    public string? InWords { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("is_admin_managed")]
    public bool? IsAdminManaged { get; set; }

    /// <summary>TBD</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>Up to 30 upcoming occurrence dates in ISO 8601 format. Empty in case of expired, suspended or deleted schedule.</summary>
    [JsonProperty("next_occurrences_on")]
    public List<string>? NextOccurrencesOn { get; set; }

    [JsonProperty("occurrences")]
    public OccurrenceList? Occurrences { get; set; }

    /// <summary>Object specifying schedule timing.</summary>
    [JsonProperty("on")]
    public Dictionary<string, dynamic>? On { get; set; }

    /// <summary>Period to use for every. One of day, week or month. For example, if set to week and every is set to 3 schedule should run every 3 weeks.</summary>
    [JsonProperty("period")]
    public string? Period { get; set; }

    /// <summary>Start date of schedule in ISO 8601 format.</summary>
    [JsonProperty("start_on")]
    public string? StartOn { get; set; }

    /// <summary>Indicates whether the schedule is Active or Paused.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The current status of the schedule. One of: active: The schedule is running. expiring: The schedule's next occurrence is its last. expired: The schedule has reached its last occurrence and is not running anymore. deleted: The schedule has been deleted and is not running anymore. paused: The schedule is paused suspended: The schedule could not be completed and was stopped. Schedules are suspended three (3) days after the charge is unsuccessful. as Omise systems will retry three (3) times, one time per day. .</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("transfer")]
    public Dictionary<string, dynamic>? Transfer { get; set; }
}
