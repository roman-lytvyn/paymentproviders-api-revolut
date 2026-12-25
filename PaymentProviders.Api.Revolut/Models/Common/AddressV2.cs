using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing address details.</summary>
public class AddressV2
{
    /// <summary>Street line 1 information.</summary>
    [JsonProperty("street_line_1")]
    public string? StreetLine1 { get; set; }

    /// <summary>Street line 2 information.</summary>
    [JsonProperty("street_line_2")]
    public string? StreetLine2 { get; set; }

    /// <summary>The region associated with the address.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>The city associated with the address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The 2-letter country code of the country associated with the address.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The postcode associated with the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }
}
