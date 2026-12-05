using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A subscription plan variation, including its ID and billing phases.</summary>
public class SubscriptionPlanVariation
{
    /// <summary>Unique identifier for the subscription plan variation.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>List of billing phases for this variation.</summary>
    [JsonProperty("phases")]
    public List<SubscriptionPlanPhase>? Phases { get; set; }
}
