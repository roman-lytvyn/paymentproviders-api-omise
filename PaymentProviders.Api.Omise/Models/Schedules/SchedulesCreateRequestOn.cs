using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Omise.Models;

/// <summary>Object specifying schedule timing.</summary>
public class SchedulesCreateRequestOn
{
    /// <seealso cref="SchedulesCreateRequestOnWeekdays"/>
    [JsonProperty("weekdays")]
    public List<string>? Weekdays { get; set; }

    [JsonProperty("days_of_month")]
    public List<long>? DaysOfMonth { get; set; }

    [JsonProperty("weekday_of_month")]
    public string? WeekdayOfMonth { get; set; }
}
