using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A subscription plan, including its name, state, and pricing variations.</summary>
public class SubscriptionPlan
{
    /// <summary>Unique identifier for the subscription plan.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the subscription plan.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The default trial period duration for this subscription plan in ISO 8601 duration format (e.g., "P14D" for 14 days). This value serves as the default trial duration for all subscriptions created from this plan. Individual subscriptions can override this value at creation time. Only days (<c>D</c>) are allowed. Time components such as hours, minutes, or seconds are not permitted.</summary>
    [JsonProperty("trial_duration")]
    public string? TrialDuration { get; set; }

    /// <summary>The state of the subscription plan. State - Description; <c>active</c> - The plan is active and can be used to create new subscriptions; <c>deactivated</c> - The plan has been deactivated and cannot be used for new subscriptions;</summary>
    /// <seealso cref="SubscriptionPlanState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The date and time the subscription plan was created in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the subscription plan was last updated in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>List of subscription plan variations.</summary>
    [JsonProperty("variations")]
    public List<SubscriptionPlanVariation>? Variations { get; set; }
}
