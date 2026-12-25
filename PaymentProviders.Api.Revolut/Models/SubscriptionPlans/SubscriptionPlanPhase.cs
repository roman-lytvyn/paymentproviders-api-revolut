using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A billing phase within a subscription plan variation, including its cycle duration, amount, and subscription items.</summary>
public class SubscriptionPlanPhase
{
    /// <summary>Unique identifier for the subscription plan phase.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The sequential order of this phase in the subscription billing lifecycle. Phases execute in ascending order based on this value: - Phase with <c>ordinal=1</c> executes first - Phase with <c>ordinal=2</c> executes second, and so on When a phase completes its <c>cycle_count</c>, the subscription automatically progresses to the phase with the next <c>ordinal</c> value. Example: A subscription with phases ordered as <c>ordinal=1</c> (trial), <c>ordinal=2</c> (regular), <c>ordinal=3</c> (discounted) will progress through them in that sequence.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>The length of each billing cycle for this phase in ISO 8601 duration format. This determines how often the customer is billed during this phase. The total time spent in a phase is <c>cycle_duration × cycle_count</c>. Common durations: Duration - Description; <c>P1M</c> - 1 month; <c>P1Y</c> - 1 year; <c>P15D</c> - 15 days; <c>P1W</c> - 1 week; <c>PT2H</c> - 2 hours; Example: If <c>cycle_duration=P1M</c> and <c>cycle_count=12</c>, the customer will be billed monthly for 12 months (1 year total).</summary>
    [JsonProperty("cycle_duration")]
    public string? CycleDuration { get; set; }

    /// <summary>Number of billing cycles for this phase before moving to the next phase. Value - Behavior; <c>null</c> or omitted - Phase continues indefinitely. The subscription remains in this phase with no automatic progression; Specific number (e.g., <c>1</c>, <c>3</c>, <c>12</c>) - After completing this many billing cycles, the subscription automatically moves to the next phase as determined by the <c>ordinal</c> field; Example: If <c>cycle_count=3</c> and <c>cycle_duration=P1M</c>, the subscription will complete 3 monthly cycles then move to the phase with the next highest <c>ordinal</c> value. If no next phase exists in after a cycle with a specific <c>cycle_count</c>, the subscription will automatically stop when it completes its cycles.</summary>
    [JsonProperty("cycle_count")]
    public long? CycleCount { get; set; }

    /// <summary>Subscription amount in minor currency units (e.g., cents for USD, pence for GBP). For example, <c>9900</c> in <c>GBP</c> represents £99.00. Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A list of subscription items for this phase.</summary>
    [JsonProperty("subscription_items")]
    public List<SubscriptionItem>? SubscriptionItems { get; set; }
}
