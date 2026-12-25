using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A guest's first and last name, used in travel-related order data.</summary>
public class Guest
{
    /// <summary>Guest's first name.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Guest's last name.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }
}
