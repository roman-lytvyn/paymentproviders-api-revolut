using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for creating a subscription plan variation, including its billing phases.</summary>
public class SubscriptionPlanVariationCreation
{
    /// <summary>List of billing phases for this variation.</summary>
    [JsonProperty("phases")]
    public List<SubscriptionPlanPhaseCreation>? Phases { get; set; }
}
