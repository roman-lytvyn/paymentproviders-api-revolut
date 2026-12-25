using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing booking information about a specific event.</summary>
public class RevolutEvent
{
    /// <summary>ISO 8601 date and time when the event starts.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>ISO 8601 date and time when the event ends.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>Legal name of the ticket vendor/event organiser.</summary>
    [JsonProperty("supplier")]
    public string? Supplier { get; set; }

    /// <summary>ISO 8601 date and time when the funds are released to merchants.</summary>
    [JsonProperty("supplier_payment_date")]
    public string? SupplierPaymentDate { get; set; }

    /// <summary>The name of the event.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The address of the event location.</summary>
    [JsonProperty("location")]
    public AddressV3? Location { get; set; }

    /// <summary>The type of the event.</summary>
    /// <seealso cref="RevolutEventCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>Indicates the relationship between the ticket vendor and the event organiser. Parameter value - Description; <c>primary</c> - The merchant is the organiser and primary distributor of the tickets; <c>secondary</c> - The merchant is a reseller, only distributing the tickets;</summary>
    /// <seealso cref="RevolutEventMarket"/>
    [JsonProperty("market")]
    public string? Market { get; set; }

    /// <summary>A list of tickets associated with the booking.</summary>
    [JsonProperty("tickets")]
    public List<Ticket>? Tickets { get; set; }
}
