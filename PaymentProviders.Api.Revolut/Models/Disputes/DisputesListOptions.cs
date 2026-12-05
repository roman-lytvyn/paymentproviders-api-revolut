using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Disputes.ListAsync</c>.</summary>
public class DisputesListOptions
{
    /// <summary>Maximum number of records to return. Used for pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>Retrieve records with a <c>created_at</c> value ≥ <c>from_created_date</c>. Use the ISO 8601 date-time format: <c>yyyy-MM-ddTHH:mm:ss[.SSSSSS]Z</c>.</summary>
    public string? FromCreatedDate { get; set; }

    /// <summary>Retrieve records with a <c>created_at</c> value ≤ <c>to_created_date</c>. Use the ISO 8601 date-time format: <c>yyyy-MM-ddTHH:mm:ss[.SSSSSS]Z</c>.</summary>
    public string? ToCreatedDate { get; set; }

    /// <summary>Filter disputes by state. Repeat the parameter to filter by multiple states. Value - Description; <c>needs_response</c> - Dispute requires your response; <c>under_review</c> - Dispute is being reviewed; <c>won</c> - Dispute resolved in your favour; <c>lost</c> - Dispute resolved against you; The parameter is case sensitive.</summary>
    /// <seealso cref="DisputesListState"/>
    public IEnumerable<string>? State { get; set; }

    /// <summary>Filter disputes by the ID of the associated payment. Repeat the parameter to filter by multiple payment IDs.</summary>
    public IEnumerable<string>? PaymentId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("limit", Limit)
            .Add("from_created_date", FromCreatedDate)
            .Add("to_created_date", ToCreatedDate)
            .AddEach("state", State)
            .AddEach("payment_id", PaymentId)
            .Values;
}
