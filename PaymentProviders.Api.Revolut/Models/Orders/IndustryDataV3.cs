using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing industry-specific information associated with the order. You can provide data for one or multiple industries in a single order. In the following cases, industry-specific info is required. Omitting this information may trigger additional scrutiny and risk mitigation actions by the Revolut risk team. Transaction type - Required for; <c>airline</c> - Airlines and Online Travel Agencies (OTAs); <c>car_rental</c> - Car Rental Merchants and Online Travel Agencies (OTAs); <c>crypto</c> - Crypto merchants; <c>marketplace</c> - Marketplace merchants; <c>event</c> - Event ticket sellers; <c>lodging</c> - Lodging providers;</summary>
public class IndustryDataV3
{
    /// <summary>Object containing additional information about an airline booking associated with the order. Use this object to provide required data to enable Revolut Flight Alerts. This feature allows users to receive real-time flight updates such as check-in reminders, boarding alerts, and notifications for cancellations or delays in the Revolut app. To enable Revolut Flight Alerts functionalities in the Revolut app, the following fields are required on order creation or update, before capturing the order: These are the specific data field requirements for merchants who must provide airline data. Note that these requirements can be extended on a case by case basis as decided by Revolut. Required for airline/charter merchants - Required for OTA merchants; <c>booking_id</c> <c>fulfillment_date</c> <c>passengers[].first_name</c> <c>passengers[].last_name</c> <c>journey_legs[].pnr</c> <c>journey_legs[].sequence</c> <c>journey_legs[].flight_number</c> <c>journey_legs[].travel_date</c> <c>journey_legs[].airline_code</c> <c>journey_legs[].departure_airport_code</c> <c>journey_legs[].arrival_airport_code</c> - <c>booking_id</c> <c>fulfillment_date</c> <c>passengers[].first_name</c> <c>passengers[].last_name</c> <c>journey_legs[].pnr</c> <c>journey_legs[].arrival_airport_code</c> ;</summary>
    [JsonProperty("airline")]
    public AirlineDataV2? Airline { get; set; }

    /// <summary>Object containing additional information about a car rental booking associated with the order. These are the specific data field requirements for merchants offering car rental. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
    [JsonProperty("car_rental")]
    public CarRentalV2? CarRental { get; set; }

    /// <summary>Object containing information about crypto transactions associated with the order. Processing crypto on-ramp transactions with Revolut has additional compliance requirements. Please reach out to your account executive for additional details. Required data fields for crypto services: For <c>seller.address</c>, only <c>country_code</c> is required. The <c>seller.phone</c> field is optional. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
    [JsonProperty("crypto")]
    public CryptoTransactionsV3? Crypto { get; set; }

    /// <summary>This object is required by Mastercard and Visa for merchants operating as marketplaces under the Merchant Category Code (MCC) <c>5262</c>. The marketplace object ensures compliance with the card schemes' regulations by providing detailed information about the seller involved in the transaction. These are the specific data field requirements for merchants who must provide marketplace data.</summary>
    [JsonProperty("marketplace")]
    public MarketplaceV3? Marketplace { get; set; }

    /// <summary>Object containing booking information for a list of event tickets associated with the order. These are the specific data field requirements for merchants who must provide event data. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
    [JsonProperty("event")]
    public EventsV2? Event { get; set; }

    /// <summary>Object containing details of a lodging booking. These are the specific data field requirements for merchants who must provide lodging data. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
    [JsonProperty("lodging")]
    public LodgingV3? Lodging { get; set; }
}
