using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>An object containing the opening hours for each day of the week. A day can have multiple intervals (e.g., closing for a lunch break).</summary>
public class OpeningHours
{
    /// <summary>Opening hours for Monday.</summary>
    [JsonProperty("monday")]
    public List<DayOpeningHoursItem>? Monday { get; set; }

    /// <summary>Opening hours for Tuesday.</summary>
    [JsonProperty("tuesday")]
    public List<DayOpeningHoursItem>? Tuesday { get; set; }

    /// <summary>Opening hours for Wednesday.</summary>
    [JsonProperty("wednesday")]
    public List<DayOpeningHoursItem>? Wednesday { get; set; }

    /// <summary>Opening hours for Thursday.</summary>
    [JsonProperty("thursday")]
    public List<DayOpeningHoursItem>? Thursday { get; set; }

    /// <summary>Opening hours for Friday.</summary>
    [JsonProperty("friday")]
    public List<DayOpeningHoursItem>? Friday { get; set; }

    /// <summary>Opening hours for Saturday.</summary>
    [JsonProperty("saturday")]
    public List<DayOpeningHoursItem>? Saturday { get; set; }

    /// <summary>Opening hours for Sunday.</summary>
    [JsonProperty("sunday")]
    public List<DayOpeningHoursItem>? Sunday { get; set; }
}
