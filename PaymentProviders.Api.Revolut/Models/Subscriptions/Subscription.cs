using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A subscription, including its state, plan, customer, payment method, and current billing cycle.</summary>
public class Subscription
{
    /// <summary>Unique identifier for the subscription.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Optional external reference for the subscription. Use this field to store your own system's identifier for easy tracking and correlation.</summary>
    [JsonProperty("external_reference")]
    public string? ExternalReference { get; set; }

    /// <summary>The state of the subscription. State - Description; <c>pending</c> - The subscription has been created but is not yet active. This typically occurs when awaiting the first payment or setup completion; <c>active</c> - The subscription is currently active and billing cycles are processing normally; <c>overdue</c> - The subscription has a failed payment and is awaiting resolution; <c>paused</c> - The subscription has been temporarily paused and no billing will occur; <c>cancelled</c> - The subscription has been cancelled and will not renew; <c>finished</c> - The subscription has completed all billing cycles (for limited-duration subscriptions);</summary>
    /// <seealso cref="SubscriptionState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Unique identifier for the customer.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Unique identifier for the subscription plan.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>The type of payment method used for the subscription. Type - Description; <c>automatic</c> - Payments are automatically charged to the customer's saved payment method; <c>manual</c> - Payments require manual processing by the customer;</summary>
    /// <seealso cref="SubscriptionPaymentMethodType"/>
    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <summary>Unique identifier for the payment method.</summary>
    [JsonProperty("payment_method_id")]
    public string? PaymentMethodId { get; set; }

    /// <summary>The date and time the subscription was created in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the subscription was last updated in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The date and time the subscription started in ISO 8601 format. This field is <c>null</c> until the subscription becomes active.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>Unique identifier for the subscription cycle.</summary>
    [JsonProperty("current_cycle_id")]
    public string? CurrentCycleId { get; set; }

    /// <summary>The trial period duration for this subscription in ISO 8601 duration format (e.g., "P14D" for 14 days). Override plan defaults Subscription plans can define a default trial duration. When creating a subscription, you can use this field to override the plan's default trial period: Field value - Behaviour - Example; Not provided - Uses the trial duration defined in the plan (if any) - Plan has <c>"P7D"</c> → subscription gets 7-day trial; Different value - Overrides the plan's default trial duration - Plan has <c>"P7D"</c> → set to <c>"P30D"</c> for promotional offer, or <c>"P3D"</c> to reduce; <c>"P0D"</c> - Explicitly skips the trial period - Plan has <c>"P7D"</c> → set to <c>"P0D"</c> to skip trial entirely; Only days (<c>D</c>) are allowed. Time components such as hours, minutes, or seconds are not permitted.</summary>
    [JsonProperty("trial_duration")]
    public string? TrialDuration { get; set; }

    /// <summary>The date and time when the subscription's trial period ends in ISO 8601 format. This value is automatically calculated by the system as: <c>start_date</c> + <c>trial_duration</c> The <c>trial_duration</c> used in the calculation comes from either: - The subscription's custom <c>trial_duration</c> (if provided at creation time), or - The plan's default <c>trial_duration</c> (if no override was specified) This field is <c>null</c> when the subscription has no trial period (e.g., when <c>trial_duration</c> is not set or is <c>"P0D"</c>).</summary>
    [JsonProperty("trial_end_date")]
    public string? TrialEndDate { get; set; }

    /// <summary>The ID of the order created for handling the setup payment for the subscription. Use the Retrieve an order endpoint with this ID to get order details, including the <c>checkout_url</c> for redirecting customers to the Hosted Payment Page or the <c>token</c> for widget integration. The order is created in parallel to the subscription and is used to collect the initial payment and save the customer's payment method for future billing cycles.</summary>
    [JsonProperty("setup_order_id")]
    public string? SetupOrderId { get; set; }

    /// <summary>A pending scheduled action on the subscription, applied at the end of the current billing cycle.</summary>
    [JsonProperty("scheduled_action")]
    public SubscriptionScheduledAction? ScheduledAction { get; set; }
}
