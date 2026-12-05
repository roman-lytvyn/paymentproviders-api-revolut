using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for updating a location. The structure of the <c>details</c> object depends on the <c>type</c> of the location.</summary>
public class LocationUpdate
{
    /// <summary>Name of the location. The <c>name</c> parameter's value must be unique across all locations.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of the location to update.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Additional details of the online location to update. Only the fields provided in the request are updated; any omitted fields retain their current values.</summary>
    [JsonProperty("details")]
    public LocationUpdateOnlineDetails? Details { get; set; }
}
