using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Disbursements.ListAsync</c>.</summary>
public class DisbursementsListOptions
{
    /// <summary>Maximum number of records to return. Used for pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>Filter records created from this date/time. Used for filtering.</summary>
    public string? From { get; set; }

    /// <summary>Filter records created until this date/time. Used for filtering.</summary>
    public string? To { get; set; }

    /// <summary>Filter disbursements by state. Repeat the parameter to filter by multiple states.</summary>
    /// <seealso cref="DisbursementState"/>
    public IEnumerable<string>? State { get; set; }

    /// <summary>Token for retrieving the next page of results. Used for pagination. To paginate through results: 1. Make an initial request with the desired <c>limit</c>. 1. The response will include a <c>next_page_token</c> if more results are available. 1. Use that token in the <c>page_token</c> parameter of your next request. 1. Repeat until <c>next_page_token</c> is not present. When using <c>page_token</c>, you must include all query parameters from the initial request (such as <c>from</c>, <c>to</c>, or other filter parameters) to maintain consistent filtering across pages.</summary>
    public string? PageToken { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("limit", Limit)
            .Add("from", From)
            .Add("to", To)
            .AddEach("state", State)
            .Add("page_token", PageToken)
            .Values;
}
