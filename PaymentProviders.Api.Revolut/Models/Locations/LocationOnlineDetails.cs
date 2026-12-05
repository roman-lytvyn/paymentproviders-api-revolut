using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Additional details of the location.</summary>
public class LocationOnlineDetails
{
    /// <summary>Domain address of the location. Required for online locations.</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }
}
