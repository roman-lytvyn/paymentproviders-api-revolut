using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Coordinates of the location.</summary>
public class GeoLocation
{
    /// <summary>The latitude of the location, in decimal degrees.</summary>
    [JsonProperty("lat")]
    public decimal? Lat { get; set; }

    /// <summary>The longitude of the location, in decimal degrees.</summary>
    [JsonProperty("lon")]
    public decimal? Lon { get; set; }
}
