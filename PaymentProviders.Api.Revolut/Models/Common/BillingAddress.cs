using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The billing address associated with the payment method.</summary>
public class BillingAddress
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

    /// <summary>Postal code of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }
}
