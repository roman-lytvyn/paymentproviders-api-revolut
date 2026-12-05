using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Terminals.ListAsync</c>.</summary>
public class TerminalsListOptions
{
    /// <summary>Filter terminals by operation mode. Value - Description; <c>pos</c> - Returns only terminals in Pay at Counter mode; <c>payment_acceptance</c> - Returns only terminals in standard checkout mode;</summary>
    /// <seealso cref="TerminalOperationMode"/>
    public string? OperationMode { get; set; }

    /// <summary>Filter results by location ID.</summary>
    public string? LocationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("operation_mode", OperationMode)
            .Add("location_id", LocationId)
            .Values;
}
