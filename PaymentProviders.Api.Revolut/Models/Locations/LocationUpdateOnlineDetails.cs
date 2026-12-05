using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Additional details of the online location to update. Only the fields provided in the request are updated; any omitted fields retain their current values.</summary>
public class LocationUpdateOnlineDetails
{
    /// <summary>Domain address of the location.</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }
}
