using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Information about the subseller on the marketplace platform.</summary>
public class MarketplaceSeller
{
    /// <summary>The ID of the seller in the merchant's internal system.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The business or legal name of the seller.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The URL of the website of the seller. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>255</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("website")]
    public string? Website { get; set; }

    /// <summary>The phone number of the seller.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>Details of a physical address.</summary>
    [JsonProperty("address")]
    public AddressV4? Address { get; set; }
}
