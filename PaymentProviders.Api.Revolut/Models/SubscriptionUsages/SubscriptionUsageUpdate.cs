using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for updating a recorded subscription usage entry's quantity or metadata.</summary>
public class SubscriptionUsageUpdate
{
    /// <summary>The quantity of consumption to record for this usage report. Supports up to 20 digits before and 20 digits after the decimal point.</summary>
    [JsonProperty("quantity")]
    public decimal? Quantity { get; set; }

    /// <summary>Key-value pairs you can attach to a usage record for your own tracking and reporting purposes. Constraint - Detail; Keys - Maximum 50 keys per record; Value types - String, number, or boolean only; Number precision - Up to 20 digits before and 20 digits after the decimal point;</summary>
    [JsonProperty("metadata")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Metadata { get; set; }
}
