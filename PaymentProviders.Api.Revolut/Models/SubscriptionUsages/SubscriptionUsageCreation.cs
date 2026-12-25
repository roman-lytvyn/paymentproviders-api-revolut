using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for recording usage against a subscription item, including the subscription ID, item code, date, and quantity.</summary>
public class SubscriptionUsageCreation
{
    /// <summary>Unique identifier for the subscription.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>A merchant-defined identifier for a usage-based subscription item. You set this code on each usage item when creating a subscription plan, and supply it when reporting consumption on Create a subscription usage endpoint to target the correct metered item. This allows a subscription with multiple usage items (e.g., <c>api_calls</c> and <c>storage_gb</c>) to receive consumption reports against the right item without relying on internal IDs. The code must be unique within a plan phase.</summary>
    [JsonProperty("subscription_item_code")]
    public string? SubscriptionItemCode { get; set; }

    /// <summary>The timestamp indicating when the consumption actually occurred. Constraint - Detail; Format - ISO 8601 date-time string (e.g., <c>YYYY-MM-DDTHH:mm:ssZ</c>); Timezone - Must be UTC; Validation - Revolut uses this to identify the applicable billing cycle. Accepted for the active cycle (<c>start_date ≤ usage_date &lt; end_date</c>), for a recently ended cycle before its <c>usage_cutoff_date</c>, and for the one next upcoming cycle. Other dates are rejected;</summary>
    [JsonProperty("usage_date")]
    public string? UsageDate { get; set; }

    /// <summary>The quantity of consumption to record for this usage report. Supports up to 20 digits before and 20 digits after the decimal point.</summary>
    [JsonProperty("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>Key-value pairs you can attach to a usage record for your own tracking and reporting purposes. Constraint - Detail; Keys - Maximum 50 keys per record; Value types - String, number, or boolean only; Number precision - Up to 20 digits before and 20 digits after the decimal point;</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
