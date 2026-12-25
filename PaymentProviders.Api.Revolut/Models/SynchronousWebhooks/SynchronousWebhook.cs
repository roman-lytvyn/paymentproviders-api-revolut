using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A synchronous webhook configuration for real-time address validation during fast checkout.</summary>
public class SynchronousWebhook
{
    /// <summary>The ID of the synchronous webhook object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A randomly generated signing key, which can be used by merchants to authenticate requests from Revolut by verifying the signature. For more information, see: Payload Signature.</summary>
    [JsonProperty("signing_key")]
    public string? SigningKey { get; set; }

    /// <summary>The valid URL of the endpoint, that uses HTTPS URL schema. Revolut sends the shipping address of the customer to this URL for validation. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Type of event this synchronous webhook is configured for. At the moment, synchronous webhooks only support address validation events.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>Unique ID representing the location where merchants sells products. For more information, see: Locations.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
