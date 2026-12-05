using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A paginated list of subscription billing cycles.</summary>
public class SubscriptionCycles
{
    /// <summary>Token for retrieving the next page of results. If not present, there are no more results to retrieve.</summary>
    [JsonProperty("next_page_token")]
    public string? NextPageToken { get; set; }

    /// <summary>List of subscription cycles.</summary>
    [JsonProperty("cycles")]
    public List<SubscriptionCycle>? Cycles { get; set; }
}
