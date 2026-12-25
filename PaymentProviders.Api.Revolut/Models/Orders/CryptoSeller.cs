using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Information about the crypto conversion affiliate. This should be provided when a customer completes a payment on a subseller's website rather than directly on the merchant's website, providing insight into the type of business conducted by the subseller. This needs to be provided only by crypto on-ramp providers for payments they are processing for conversion affiliates. For their own payments, <c>seller</c> can be omitted.</summary>
public class CryptoSeller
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

    /// <summary>Address of the crypto seller. Only <c>country_code</c> is required.</summary>
    [JsonProperty("address")]
    public CryptoSellerAddress? Address { get; set; }

    /// <summary>A string representing the four-digit Merchant Category Code (MCC) of the conversion affiliate.</summary>
    [JsonProperty("mcc")]
    public string? Mcc { get; set; }
}
