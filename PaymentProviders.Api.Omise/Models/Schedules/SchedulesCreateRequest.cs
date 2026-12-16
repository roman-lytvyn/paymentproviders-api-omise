using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

public class SchedulesCreateRequest
{
    /// <summary>How often schedule should run when applied to period</summary>
    [JsonProperty("every")]
    public long? Every { get; set; }

    /// <summary>Period to use for every</summary>
    /// <seealso cref="SchedulesCreateRequestPeriod"/>
    [JsonProperty("period")]
    public string? Period { get; set; }

    /// <summary>Start date of schedule in ISO 8601 format</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>End date of schedule in ISO 8601 format</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>Object specifying schedule timing.</summary>
    [JsonProperty("on")]
    public SchedulesCreateRequestOn? On { get; set; }

    [JsonProperty("charge")]
    public SchedulesCreateRequestCharge? Charge { get; set; }

    [JsonProperty("transfer")]
    public SchedulesCreateRequestTransfer? Transfer { get; set; }
}
