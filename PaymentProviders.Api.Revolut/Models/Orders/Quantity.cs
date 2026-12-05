using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object representing the quantity details of a line item, including the amount and its associated unit of measurement.</summary>
public class Quantity
{
    /// <summary>The number of units of the line item.</summary>
    [JsonProperty("value")]
    public decimal? Value { get; set; }

    /// <summary>The measurement unit for the quantity, such as <c>cm</c>, or <c>kg</c>.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }
}
