using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The details of the check for card payment. Only for orders with successful payments.</summary>
public class CardChecksV2
{
    /// <summary>The details of the 3D Secure check. Only for orders with successful payments. Not returned for Apple Pay and Google Pay payments.</summary>
    [JsonProperty("three_ds")]
    public CardChecksV2ThreeDs? ThreeDs { get; set; }

    /// <summary>The result of CVV verification. Parameter value - Description; <c>match</c> - CVV matches the card's CVV; <c>not_match</c> - CVV does not match the card's CVV; <c>incorrect</c> - CVV format is incorrect for this type of card; <c>not_processed</c> - CVV verification was not performed;</summary>
    /// <seealso cref="CardChecksV2CvvVerification"/>
    [JsonProperty("cvv_verification")]
    public string? CvvVerification { get; set; }

    /// <summary>The result of address verification.</summary>
    /// <seealso cref="CardChecksV2Address"/>
    [JsonProperty("address")]
    public string? Address { get; set; }

    /// <summary>The result of postcode verification.</summary>
    /// <seealso cref="CardChecksV2Postcode"/>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>The result of cardholder verification.</summary>
    /// <seealso cref="CardChecksV2Cardholder"/>
    [JsonProperty("cardholder")]
    public string? Cardholder { get; set; }
}
