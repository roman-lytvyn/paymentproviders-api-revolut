using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details about a tax applied to the line item, including its name and the corresponding amount.</summary>
public class Tax
{
    /// <summary>The specific name or designation of the tax applied to the line item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The monetary value of the tax in minor currency units (e.g., cents for EUR).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
