using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A paginated list of subscription plans.</summary>
public class SubscriptionPlans
{
    /// <summary>Token for retrieving the next page of results. If not present, there are no more results to retrieve.</summary>
    [JsonProperty("next_page_token")]
    public string? NextPageToken { get; set; }

    /// <summary>List of subscription plans.</summary>
    [JsonProperty("subscription_plans")]
    public List<SubscriptionPlan>? SubscriptionPlansValue { get; set; }
}
