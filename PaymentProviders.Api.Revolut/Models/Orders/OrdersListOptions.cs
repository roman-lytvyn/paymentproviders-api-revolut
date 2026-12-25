using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Orders.ListAsync</c>.</summary>
public class OrdersListOptions
{
    /// <summary>Maximum number of records to return. Used for pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>Filter records created from this date/time. Used for filtering.</summary>
    public string? From { get; set; }

    /// <summary>Filter records created until this date/time. Used for filtering.</summary>
    public string? To { get; set; }

    /// <summary>Filter orders by the ID of the customer.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Filter orders by your own order reference set in <c>merchant_order_data.reference</c>.</summary>
    public string? MerchantOrderDataReference { get; set; }

    /// <summary>Filter orders by state. Repeat the parameter to filter by multiple states.</summary>
    /// <seealso cref="OrderState"/>
    public IEnumerable<string>? State { get; set; }

    /// <summary>Filter results by location ID.</summary>
    public string? LocationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("limit", Limit)
            .Add("from", From)
            .Add("to", To)
            .Add("customer_id", CustomerId)
            .Add("merchant_order_data_reference", MerchantOrderDataReference)
            .AddEach("state", State)
            .Add("location_id", LocationId)
            .Values;
}
