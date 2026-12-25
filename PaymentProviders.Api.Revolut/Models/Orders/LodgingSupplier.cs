using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing supplier information about the lodging provider.</summary>
public class LodgingSupplier
{
    /// <summary>Unique identifier of the lodging supplier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Legal name of the lodging supplier.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>ISO 8601 date and time when the funds are released to merchants.</summary>
    [JsonProperty("payment_date")]
    public string? PaymentDate { get; set; }
}
