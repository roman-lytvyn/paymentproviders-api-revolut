using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Address of the crypto seller. Only <c>country_code</c> is required.</summary>
public class CryptoSellerAddress
{
    /// <summary>Primary address line.</summary>
    [JsonProperty("street_line_1")]
    public string? StreetLine1 { get; set; }

    /// <summary>Secondary address line, such as floor and apartment number.</summary>
    [JsonProperty("street_line_2")]
    public string? StreetLine2 { get; set; }

    /// <summary>State or province of the address.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>City of the address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>ISO 2-letter country code.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The subdivision code represents the state, province, or region within the country, following the ISO 3166-2 standard. This code uniquely identifies subdivisions within a country. For example, for London in the United Kingdom, use <c>GB-LND</c>. Required when the <c>country_code</c> is a country with ISO 3166-2 subdivisions. For countries without subdivisions, omit this parameter. The two-letter prefix must match the <c>country_code</c>. Empty values are not accepted.</summary>
    [JsonProperty("country_subdivision_code")]
    public string? CountrySubdivisionCode { get; set; }

    /// <summary>Postal code of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }
}
