using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object for providing additional information stored in the merchant's order management system.</summary>
public class MerchantOrderDataV2
{
    /// <summary>The URL of the order confirmation page stored in the merchant's order management system. This URL will be included in the order confirmation email for payments made via Revolut Pay. If specified, this URL will override the default link to the merchant's Business website configured in the Revolut Business account. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("order_confirmation_url")]
    public string? OrderConfirmationUrl { get; set; }

    /// <summary>The URL where the customer can complete payment for the order after a failed merchant-initiated transaction. When a merchant-initiated transaction fails due to insufficient funds and this URL is set, the Revolut app shows a Complete Payment button on the failed transaction screen. When the customer taps it, they are redirected to this URL, where they can re-initiate payment for the original order on your website. Provide a URL that leads to your checkout or an order management page where the customer can re-attempt the payment for that specific order (for example, a "manage my order" login page). Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("retry_payment_url")]
    public string? RetryPaymentUrl { get; set; }

    /// <summary>Merchant order ID for external reference. Use this field to set the ID that your own system can use to easily track orders.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
