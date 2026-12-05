using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A single billing cycle of a subscription, including its state, dates, and associated order.</summary>
public class SubscriptionCycle
{
    /// <summary>Unique identifier for the subscription cycle.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier for the subscription.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>Unique identifier for the subscription plan phase.</summary>
    [JsonProperty("plan_variation_phase_id")]
    public string? PlanVariationPhaseId { get; set; }

    /// <summary>The sequential cycle number within the subscription. Starts at <c>1</c> for the first cycle and increments with each new billing cycle.</summary>
    [JsonProperty("number")]
    public long? Number { get; set; }

    /// <summary>The unique identifier of the previous billing cycle. This field is <c>null</c> for the first cycle in a subscription.</summary>
    [JsonProperty("previous_cycle_id")]
    public string? PreviousCycleId { get; set; }

    /// <summary>The state of the subscription cycle. State - Description; <c>pending</c> - The cycle has been created but has not yet started. A cycle can enter this state automatically when usage is reported for a future cycle via <c>POST /api/subscription-usages</c>; <c>active</c> - The cycle is currently active and in progress; <c>finished</c> - The cycle has completed;</summary>
    /// <seealso cref="SubscriptionCycleState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The date and time the subscription cycle starts in ISO 8601 format.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The date and time the subscription cycle ends in ISO 8601 format.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The deadline for submitting or correcting usage records for this cycle, in ISO 8601 format. Set to 12 hours after the cycle's <c>end_date</c> by default. After this time, Revolut aggregates all reported usage records and creates the <c>post_billing_order_id</c> to initiate the charge. Only present for cycles that include usage-based subscription items.</summary>
    [JsonProperty("usage_cutoff_date")]
    public string? UsageCutoffDate { get; set; }

    /// <summary>Permanent order ID used to retrieve, capture, cancel, or refund an order after authorization.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The ID of the order created after the cycle's <c>usage_cutoff_date</c> to charge usage-based items accumulated during the cycle. Scenario - Detail; Ongoing subscription - This order also acts as the next cycle's <c>order_id</c>, combining usage post-billing for the current cycle with pre-billing for the next; Last cycle - A standalone finishing order is created to charge all usage from this cycle; Subscription ended with unpaid cycles - The finishing order consolidates all outstanding usage charges, including any from previous cycles where payment failed; Only present for cycles that include usage-based subscription items.</summary>
    [JsonProperty("post_billing_order_id")]
    public string? PostBillingOrderId { get; set; }

    /// <summary>Indicates whether this billing cycle occurs during the subscription's trial period. This value is automatically calculated by the system based on the cycle's timing relative to the subscription's trial period. Returns <c>true</c> if the cycle is within the trial period (before <c>trial_end_date</c>), otherwise <c>false</c>. Trial cycles typically have different billing behavior, such as reduced or zero charges.</summary>
    [JsonProperty("trial")]
    public bool? Trial { get; set; }
}
