using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A paginated list of subscription usage entries.</summary>
public class SubscriptionUsages
{
    /// <summary>Token for retrieving the next page of results. Use this token as the value of the <c>page_token</c> query parameter in your next request to retrieve the next page. If not present, there are no more results to retrieve.</summary>
    [JsonProperty("next_page_token")]
    public string? NextPageToken { get; set; }

    /// <summary>List of subscription usages.</summary>
    [JsonProperty("subscription_usages")]
    public List<SubscriptionUsage>? SubscriptionUsagesValue { get; set; }
}
