using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing details of an individual lodging entry.</summary>
public class LodgingItem
{
    /// <summary>ISO 8601 date and time of the check-in.</summary>
    [JsonProperty("check_in_date")]
    public string? CheckInDate { get; set; }

    /// <summary>ISO 8601 date and time of the check-out.</summary>
    [JsonProperty("check_out_date")]
    public string? CheckOutDate { get; set; }

    /// <summary>The type of the accommodation associated with the booking.</summary>
    /// <seealso cref="LodgingCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>Object containing supplier information about the lodging provider.</summary>
    [JsonProperty("supplier")]
    public LodgingSupplier? Supplier { get; set; }

    /// <summary>Indicates whether the booking terms are fixed or flexible. Parameter value - Description; <c>fixed</c> - Non-modifiable once confirmed; <c>flexible</c> - Allows modifications or cancellations under specified conditions;</summary>
    /// <seealso cref="LodgingBookingType"/>
    [JsonProperty("booking_type")]
    public string? BookingType { get; set; }

    /// <summary>Parameter indicating whether the booking is refundable, partially refundable, or not refundable.</summary>
    /// <seealso cref="Refundability"/>
    [JsonProperty("refundability")]
    public string? Refundability { get; set; }

    /// <summary>Address of the accommodation.</summary>
    [JsonProperty("location")]
    public LodgingLocation? Location { get; set; }

    /// <summary>List of guests associated with the booking.</summary>
    [JsonProperty("guests")]
    public List<Guest>? Guests { get; set; }
}
