using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details of a discount applied to the line item, including its name and monetary value.</summary>
public class Discount
{
    /// <summary>The specific name or label of the discount applied to the line item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The monetary value of the discount.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
