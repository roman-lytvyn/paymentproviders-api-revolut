using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing details of a lodging booking. These are the specific data field requirements for merchants who must provide lodging data. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
public class LodgingV3
{
    /// <summary>A unique identifier provided by the merchant associated with the order. This <c>booking_id</c> is used to reference and correlate booking information with the Merchant API and the merchant's internal system.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>List of lodging entries associated with this booking.</summary>
    [JsonProperty("lodgings")]
    public List<LodgingItem>? Lodgings { get; set; }
}
