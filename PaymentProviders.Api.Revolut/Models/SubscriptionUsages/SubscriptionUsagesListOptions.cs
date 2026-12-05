using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>SubscriptionUsages.ListAsync</c>.</summary>
public class SubscriptionUsagesListOptions
{
    /// <summary>Maximum number of records to return. Used for pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>Filter usage records with a <c>usage_date</c> on or after this date and time.</summary>
    public string? FromUsageDate { get; set; }

    /// <summary>Filter usage records with a <c>usage_date</c> before this date and time.</summary>
    public string? ToUsageDate { get; set; }

    /// <summary>Filter usages by the ID of the subscription.</summary>
    public string? SubscriptionId { get; set; }

    /// <summary>Filter usages by the ID of the subscription cycle.</summary>
    public string? SubscriptionCycleId { get; set; }

    /// <summary>Token for retrieving the next page of results. Used for pagination. To paginate through results: 1. Make an initial request with the desired <c>limit</c>. 1. The response will include a <c>next_page_token</c> if more results are available. 1. Use that token in the <c>page_token</c> parameter of your next request. 1. Repeat until <c>next_page_token</c> is not present. When using <c>page_token</c>, you must include all query parameters from the initial request (such as <c>from</c>, <c>to</c>, or other filter parameters) to maintain consistent filtering across pages.</summary>
    public string? PageToken { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("limit", Limit)
            .Add("from_usage_date", FromUsageDate)
            .Add("to_usage_date", ToUsageDate)
            .Add("subscription_id", SubscriptionId)
            .Add("subscription_cycle_id", SubscriptionCycleId)
            .Add("page_token", PageToken)
            .Values;
}
