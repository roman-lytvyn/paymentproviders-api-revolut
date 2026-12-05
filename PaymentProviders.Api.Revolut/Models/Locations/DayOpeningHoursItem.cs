using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class DayOpeningHoursItem
{
    /// <summary>The local time when the interval begins. The format is <c>hh:mm[:ss]</c>; seconds are optional and must be <c>00</c> if provided.</summary>
    [JsonProperty("from")]
    public string? From { get; set; }

    /// <summary>The local time when the interval ends. The format is <c>hh:mm[:ss]</c>; seconds are optional and must be <c>00</c> if provided.</summary>
    [JsonProperty("to")]
    public string? To { get; set; }
}
