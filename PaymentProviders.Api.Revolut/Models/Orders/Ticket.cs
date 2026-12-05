using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing information about a ticket associated with the booking.</summary>
public class Ticket
{
    /// <summary>A unique identifier provided by the merchant associated with the ticket.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Indicates whether the ticket is transferable to another buyer.</summary>
    [JsonProperty("transferable")]
    public bool? Transferable { get; set; }

    /// <summary>Parameter indicating whether the booking is refundable, partially refundable, or not refundable.</summary>
    /// <seealso cref="Refundability"/>
    [JsonProperty("refundability")]
    public string? Refundability { get; set; }
}
