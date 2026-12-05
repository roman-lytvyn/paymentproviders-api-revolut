using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Locations.ListAsync</c>.</summary>
public class LocationsListOptions
{
    /// <summary>Filter the list by location type.</summary>
    /// <seealso cref="LocationsListType"/>
    public string? Type { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("type", Type)
            .Values;
}
