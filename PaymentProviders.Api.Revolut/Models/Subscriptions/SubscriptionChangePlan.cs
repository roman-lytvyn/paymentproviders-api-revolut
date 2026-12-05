using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for changing a subscription's plan variation, including the new variation ID and scheduling.</summary>
public class SubscriptionChangePlan
{
    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>Unique identifier for the subscription plan phase.</summary>
    [JsonProperty("plan_variation_phase_id")]
    public string? PlanVariationPhaseId { get; set; }

    /// <summary>When the plan change should take effect. Value - Description; <c>at_cycle_end</c> - The change is applied at the end of the current billing cycle;</summary>
    [JsonProperty("scheduled")]
    public string? Scheduled { get; set; }

    /// <summary>The reason for the scheduled action. This field is informational and does not affect how the action is processed. Value - Description; <c>customer_request</c> - The action was requested by the customer; <c>merchant_request</c> - The action was initiated by the merchant;</summary>
    /// <seealso cref="SubscriptionChangePlanReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
