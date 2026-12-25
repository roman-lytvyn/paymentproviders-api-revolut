using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class LocationCreationDetails
{
    /// <summary>Domain address of the location. Required for online locations.</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }

    /// <summary>Details of a physical address.</summary>
    [JsonProperty("address")]
    public AddressV3? Address { get; set; }

    /// <summary>Coordinates of the location.</summary>
    [JsonProperty("geo_location")]
    public GeoLocation? GeoLocation { get; set; }

    /// <summary>An object containing the opening hours for each day of the week. A day can have multiple intervals (e.g., closing for a lunch break).</summary>
    [JsonProperty("opening_hours")]
    public OpeningHours? OpeningHours { get; set; }
}
