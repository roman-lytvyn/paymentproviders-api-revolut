using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Location object represents merchant locations depending on type.</summary>
public class Location
{
    /// <summary>Unique ID representing the location where merchants sells products. For more information, see: Locations.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Name of the location. The <c>name</c> parameter's value must be unique across all locations.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of the location. Value - Description; <c>online</c> - Represents an online store; <c>physical</c> - Represents a physical point of sale;</summary>
    /// <seealso cref="LocationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Additional details of the location.</summary>
    [JsonProperty("details")]
    public LocationOnlineDetails? Details { get; set; }
}
