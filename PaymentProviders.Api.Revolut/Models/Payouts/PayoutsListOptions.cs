using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Payouts.ListAsync</c>.</summary>
public class PayoutsListOptions
{
    /// <summary>Filter the results by one or more ISO 4217 currency codes in upper case. Repeat the parameter to filter by multiple currencies.</summary>
    public IEnumerable<string>? Currency { get; set; }

    /// <summary>The maximum number of payouts returned per page. Used for pagination. If not provided, all payouts are returned.</summary>
    public long? Limit { get; set; }

    /// <summary>Retrieve records with a <c>created_at</c> value ≥ <c>from_created_date</c>. Use the ISO 8601 date-time format: <c>yyyy-MM-ddTHH:mm:ss[.SSSSSS]Z</c>.</summary>
    public string? FromCreatedDate { get; set; }

    /// <summary>Retrieve records with a <c>created_at</c> value ≤ <c>to_created_date</c>. Use the ISO 8601 date-time format: <c>yyyy-MM-ddTHH:mm:ss[.SSSSSS]Z</c>.</summary>
    public string? ToCreatedDate { get; set; }

    /// <summary>Filter payouts by state. Repeat the parameter to filter by multiple states.</summary>
    /// <seealso cref="PayoutState"/>
    public IEnumerable<string>? State { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .AddEach("currency", Currency)
            .Add("limit", Limit)
            .Add("from_created_date", FromCreatedDate)
            .Add("to_created_date", ToCreatedDate)
            .AddEach("state", State)
            .Values;
}
