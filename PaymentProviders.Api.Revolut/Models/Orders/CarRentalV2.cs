using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing additional information about a car rental booking associated with the order. These are the specific data field requirements for merchants offering car rental. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
public class CarRentalV2
{
    /// <summary>A unique identifier provided by the merchant associated with the order. This <c>booking_id</c> is used to reference and correlate booking information with the Merchant API and the merchant's internal system.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>The UTC date and time of the pick-up.</summary>
    [JsonProperty("pick_up_date")]
    public string? PickUpDate { get; set; }

    /// <summary>Object containing address details.</summary>
    [JsonProperty("pick_up_location")]
    public AddressV2? PickUpLocation { get; set; }

    /// <summary>The UTC date and time of the drop-off.</summary>
    [JsonProperty("drop_off_date")]
    public string? DropOffDate { get; set; }

    /// <summary>Object containing address details.</summary>
    [JsonProperty("drop_off_location")]
    public AddressV2? DropOffLocation { get; set; }

    /// <summary>Parameter indicating whether the booking is refundable, partially refundable, or not refundable.</summary>
    /// <seealso cref="Refundability"/>
    [JsonProperty("refundability")]
    public string? Refundability { get; set; }

    /// <summary>Object containing distance limit information.</summary>
    [JsonProperty("distance_limit")]
    public CarRentalV2DistanceLimit? DistanceLimit { get; set; }
}
