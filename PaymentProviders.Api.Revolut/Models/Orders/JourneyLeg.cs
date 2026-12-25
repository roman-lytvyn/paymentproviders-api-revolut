using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A single leg of a journey, including departure and arrival airports, flight details, and airline information.</summary>
public class JourneyLeg
{
    /// <summary>Sequence of the journey legs. Increment by 1 for each flight included in the ticket. For example: For a <c>FRA &gt; LHR &gt; DUB &gt; LHR &gt; FRA</c> journey the sequence will be assigned as: - <c>FRA &gt; LHR</c>: 1 - <c>LHR &gt; DUB</c>: 2 - <c>DUB &gt; LHR</c>: 3 - <c>LHR &gt; FRA</c>: 4</summary>
    [JsonProperty("sequence")]
    public long? Sequence { get; set; }

    /// <summary>The IATA 3-letter airport code for the departure airport.</summary>
    [JsonProperty("departure_airport_code")]
    public string? DepartureAirportCode { get; set; }

    /// <summary>The IATA 3-letter airport code for the arrival airport.</summary>
    [JsonProperty("arrival_airport_code")]
    public string? ArrivalAirportCode { get; set; }

    /// <summary>The flight identifier, without airline code.</summary>
    [JsonProperty("flight_number")]
    public string? FlightNumber { get; set; }

    /// <summary>The fare base code for the given journey leg.</summary>
    [JsonProperty("fare_base_code")]
    public string? FareBaseCode { get; set; }

    /// <summary>The UTC date and time of the flight departure for the given journey leg.</summary>
    [JsonProperty("travel_date")]
    public string? TravelDate { get; set; }

    /// <summary>The name of the airline associated with the journey leg.</summary>
    [JsonProperty("airline_name")]
    public string? AirlineName { get; set; }

    /// <summary>The IATA 2-letter accounting code identifying the airline associated with the journey leg.</summary>
    [JsonProperty("airline_code")]
    public string? AirlineCode { get; set; }

    /// <summary>The Passenger Name Record (PNR) for the journey leg issued by the airline. PNR is a unique identifier for the booking, acting as a digital certificate allowing passengers to retrieve or manage their booking details. This is a required field for OTAs.</summary>
    [JsonProperty("pnr")]
    public string? Pnr { get; set; }
}
