using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing additional information about an airline booking associated with the order. Use this object to provide required data to enable Revolut Flight Alerts. This feature allows users to receive real-time flight updates such as check-in reminders, boarding alerts, and notifications for cancellations or delays in the Revolut app. To enable Revolut Flight Alerts functionalities in the Revolut app, the following fields are required on order creation or update, before capturing the order: These are the specific data field requirements for merchants who must provide airline data. Note that these requirements can be extended on a case by case basis as decided by Revolut. Required for airline/charter merchants - Required for OTA merchants; <c>booking_id</c> <c>fulfillment_date</c> <c>passengers[].first_name</c> <c>passengers[].last_name</c> <c>journey_legs[].pnr</c> <c>journey_legs[].sequence</c> <c>journey_legs[].flight_number</c> <c>journey_legs[].travel_date</c> <c>journey_legs[].airline_code</c> <c>journey_legs[].departure_airport_code</c> <c>journey_legs[].arrival_airport_code</c> - <c>booking_id</c> <c>fulfillment_date</c> <c>passengers[].first_name</c> <c>passengers[].last_name</c> <c>journey_legs[].pnr</c> <c>journey_legs[].arrival_airport_code</c> ;</summary>
public class AirlineDataV2
{
    /// <summary>A unique identifier provided by the merchant associated with the order. This <c>booking_id</c> is used to reference and correlate booking information with the Merchant API and the merchant's internal system.</summary>
    [JsonProperty("booking_id")]
    public string? BookingId { get; set; }

    /// <summary>The UTC date and time of the final journey leg. The following limitations apply: - When creating or updating an order, <c>fulfillment_date</c> cannot be set to a date in the past. - When updating an order, if the current <c>fulfillment_date</c> value is already in the past, it cannot be modified. The date must remain as is to maintain data integrity for completed transactions.</summary>
    [JsonProperty("fulfillment_date")]
    public string? FulfillmentDate { get; set; }

    /// <summary>Flag indicating whether the order includes actual ticket purchases. Set to <c>true</c> if the order contains ticket purchases, and <c>false</c> if it does not (e.g., it only contains seat reservations, or baggage upgrades). This field is required for activating Revolut Flight Alerts functionalities within the Revolut app. Provide the info on order creation or update, before capturing the order.</summary>
    [JsonProperty("tickets_purchase")]
    public bool? TicketsPurchase { get; set; }

    /// <summary>The type of the ticket. Parameter value - Description; <c>fixed</c> - Non-modifiable once confirmed; <c>flexible</c> - Allows modifications or cancellations under specified conditions;</summary>
    /// <seealso cref="AirlineDataV2TicketType"/>
    [JsonProperty("ticket_type")]
    public string? TicketType { get; set; }

    /// <summary>The code of the Computer Reservation System (CRS) used to make the booking and purchase the ticket.</summary>
    [JsonProperty("crs_code")]
    public string? CrsCode { get; set; }

    /// <summary>Parameter indicating whether this order is related to a new ticket reservation or a modification of an existing one.</summary>
    /// <seealso cref="AirlineDataV2TicketChangeIndicator"/>
    [JsonProperty("ticket_change_indicator")]
    public string? TicketChangeIndicator { get; set; }

    /// <summary>Parameter indicating whether the booking is refundable, partially refundable, or not refundable.</summary>
    /// <seealso cref="Refundability"/>
    [JsonProperty("refundability")]
    public string? Refundability { get; set; }

    /// <summary>Array containing information of passengers associated with the booking.</summary>
    [JsonProperty("passengers")]
    public List<Passenger>? Passengers { get; set; }

    /// <summary>Array containing information of journey legs associated with the booking. This field is required for activating Revolut Flight Alerts functionalities within the Revolut app. This information is used to compile a tracking widget that provides real-time updates on flight status and sends notifications, such as a check-in reminders, boarding alerts, and notifications for cancellations or delays. To enable the widget the following fields are required on order creation or update, before capturing the order:</summary>
    [JsonProperty("journey_legs")]
    public List<JourneyLeg>? JourneyLegs { get; set; }

    /// <summary>URL to the online portal for managing the airline booking, which includes check-in functionality. This URL may be a personalised, pre-populated check-in link specific to the user or a generic link, and it is essential for enabling direct access to booking details within the Revolut app. This field is required for activating Revolut Flight Alerts functionalities within the Revolut app. Provide the info on order creation or update, before capturing the order. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("booking_url")]
    public string? BookingUrl { get; set; }
}
