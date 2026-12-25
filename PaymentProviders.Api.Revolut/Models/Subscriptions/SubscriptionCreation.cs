using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for creating a new subscription, including the plan variation, customer, and optional trial configuration.</summary>
public class SubscriptionCreation
{
    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>Unique identifier for the customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Optional external reference for the subscription. Use this field to store your own system's identifier for easy tracking and correlation.</summary>
    [JsonProperty("external_reference")]
    public string? ExternalReference { get; set; }

    /// <summary>The URL to which the customer is redirected after completing the setup order on the Revolut Hosted Payment Page. When provided, the response will include a <c>setup_order_id</c>. Use the Retrieve an order endpoint with this <c>setup_order_id</c> to get the <c>checkout_url</c> for redirecting the customer to the Hosted Payment Page. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("setup_order_redirect_url")]
    public string? SetupOrderRedirectUrl { get; set; }

    /// <summary>The trial period duration for this subscription in ISO 8601 duration format (e.g., "P14D" for 14 days). Override plan defaults Subscription plans can define a default trial duration. When creating a subscription, you can use this field to override the plan's default trial period: Field value - Behaviour - Example; Not provided - Uses the trial duration defined in the plan (if any) - Plan has <c>"P7D"</c> → subscription gets 7-day trial; Different value - Overrides the plan's default trial duration - Plan has <c>"P7D"</c> → set to <c>"P30D"</c> for promotional offer, or <c>"P3D"</c> to reduce; <c>"P0D"</c> - Explicitly skips the trial period - Plan has <c>"P7D"</c> → set to <c>"P0D"</c> to skip trial entirely; Only days (<c>D</c>) are allowed. Time components such as hours, minutes, or seconds are not permitted.</summary>
    [JsonProperty("trial_duration")]
    public string? TrialDuration { get; set; }
}
