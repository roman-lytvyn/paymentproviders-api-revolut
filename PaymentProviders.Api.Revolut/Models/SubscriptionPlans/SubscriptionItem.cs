using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A subscription item that defines a billing line within a plan phase. Can be either a fixed-fee (flat) item or a metered (usage) item.</summary>
public class SubscriptionItem
{
    /// <summary>The unique identifier of the subscription item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the subscription item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The type of subscription item.</summary>
    /// <seealso cref="SubscriptionItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The number of units grouped together as a single billable package. Used to enable pricing of items that are too inexpensive to charge individually. For example, a <c>package_size</c> of <c>1000</c> with a unit price of 10 minor units (£0.10 in GBP) lets you sell 1000 tokens for £0.10 — effectively pricing each token at £0.0001, below the minimum chargeable amount. Set to <c>1</c> to price each unit individually.</summary>
    [JsonProperty("package_size")]
    public decimal? PackageSize { get; set; }

    /// <summary>The unit of measurement for the item.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }

    /// <summary>The quantity of the item.</summary>
    [JsonProperty("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>Amount in minor currency units (e.g., cents for USD).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Graduated pricing tiers. Mutually exclusive with <c>amount</c>.</summary>
    [JsonProperty("tiers")]
    public List<SubscriptionItemTier>? Tiers { get; set; }

    /// <summary>A merchant-defined identifier for a usage-based subscription item. You set this code on each usage item when creating a subscription plan, and supply it when reporting consumption on Create a subscription usage endpoint to target the correct metered item. This allows a subscription with multiple usage items (e.g., <c>api_calls</c> and <c>storage_gb</c>) to receive consumption reports against the right item without relying on internal IDs. The code must be unique within a plan phase.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The method used to aggregate usage events over a billing cycle to calculate the chargeable amount. Value - Behaviour; <c>sum</c> - Totals all reported usage events during the cycle. Use for cumulative metrics (e.g., API calls, data transferred); <c>latest</c> - Uses the most recently reported value at the end of the cycle. If no usage is reported in a cycle, <c>0</c> is used — values do not carry over from previous cycles. Use for gauge-style metrics (e.g., active seats); <c>max</c> - Uses the peak value reported during the cycle. Use for capacity-based billing (e.g., max concurrent connections);</summary>
    /// <seealso cref="UsageAggregationMethod"/>
    [JsonProperty("usage_aggregation_method")]
    public string? UsageAggregationMethod { get; set; }
}
