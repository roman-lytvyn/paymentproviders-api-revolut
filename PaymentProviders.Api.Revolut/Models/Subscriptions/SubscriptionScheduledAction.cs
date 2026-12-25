using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A pending scheduled action on the subscription, applied at the end of the current billing cycle.</summary>
public class SubscriptionScheduledAction
{
    /// <summary>The type of the scheduled action. Value - Description; <c>cancel</c> - A cancellation scheduled to take effect at the end of the current billing cycle; <c>change_plan_variation</c> - A plan variation change scheduled to take effect at the end of the current billing cycle;</summary>
    /// <seealso cref="SubscriptionScheduledActionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The reason for the scheduled action. This field is informational and does not affect how the action is processed. Value - Description; <c>customer_request</c> - The action was requested by the customer; <c>merchant_request</c> - The action was initiated by the merchant;</summary>
    /// <seealso cref="SubscriptionChangePlanReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("plan_variation_id")]
    public string? PlanVariationId { get; set; }

    /// <summary>Unique identifier for the subscription plan phase.</summary>
    [JsonProperty("plan_variation_phase_id")]
    public string? PlanVariationPhaseId { get; set; }
}
