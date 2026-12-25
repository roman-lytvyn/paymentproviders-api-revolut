using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A pricing tier for a subscription item, defining a per-unit amount within a quantity range.</summary>
public class SubscriptionItemTier
{
    /// <summary>The upper bound of the tier (exclusive). Null means unlimited.</summary>
    [JsonProperty("upper_quantity_threshold")]
    public decimal? UpperQuantityThreshold { get; set; }

    /// <summary>Per-unit amount in minor currency units (e.g., cents for USD) charged for usage within this tier's threshold range.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }
}
