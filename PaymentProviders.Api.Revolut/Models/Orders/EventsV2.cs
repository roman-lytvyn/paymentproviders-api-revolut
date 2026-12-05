using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing booking information for a list of event tickets associated with the order. These are the specific data field requirements for merchants who must provide event data. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
public class EventsV2
{
    /// <summary>A unique identifier provided by the merchant associated with the order. This <c>booking_id</c> is used to reference and correlate booking information with the Merchant API and the merchant's internal system.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>A list of events associated with the booking.</summary>
    [JsonProperty("events")]
    public List<RevolutEvent>? Events { get; set; }
}
