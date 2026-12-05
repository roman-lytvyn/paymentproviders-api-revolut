using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A passenger's first and last name, used in travel-related order data.</summary>
public class Passenger
{
    /// <summary>Passenger's first name.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Passenger's last name.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }
}
