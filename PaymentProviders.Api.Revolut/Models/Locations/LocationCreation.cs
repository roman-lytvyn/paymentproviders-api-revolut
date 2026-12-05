using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for creating a location. The structure of the <c>details</c> object depends on the <c>type</c> of the location.</summary>
public class LocationCreation
{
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
