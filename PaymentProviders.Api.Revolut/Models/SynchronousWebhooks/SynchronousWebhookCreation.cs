using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The <c>SynchronousWebhook</c> object allows merchants to register endpoints on their backend for receiving predefined event types. Currently, only address validation events are available. In addition, merchants can specify locations representing their online stores, enabling them to set up different webhooks for different stores.</summary>
public class SynchronousWebhookCreation
{
    /// <summary>Type of event this synchronous webhook is configured for. At the moment, synchronous webhooks only support address validation events.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>The valid URL of the endpoint, that uses HTTPS URL schema. Revolut sends the shipping address of the customer to this URL for validation. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Unique ID representing the location where merchants sells products. For more information, see: Locations.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
