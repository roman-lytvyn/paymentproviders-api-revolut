using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details of an individual shipment.</summary>
public class Shipment
{
    /// <summary>Name of the company handling the shipment.</summary>
    [JsonProperty("shipping_company_name")]
    public string? ShippingCompanyName { get; set; }

    /// <summary>Unique tracking number for the shipment.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>Estimated delivery date and time for the shipment. The time should also include the customer's timezone.</summary>
    [JsonProperty("estimated_delivery_date")]
    public string? EstimatedDeliveryDate { get; set; }

    /// <summary>An HTTP/HTTPS URL where the shipment can be tracked. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("tracking_url")]
    public string? TrackingUrl { get; set; }
}
