using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The details of the card and its eligibility for disbursements.</summary>
public class CardDetails
{
    /// <summary>The ISO 2-letter country code of the country the card was issued in.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The brand of the card. Returned for Visa and Mastercard cards only. Omitted from the response for other card schemes.</summary>
    /// <seealso cref="CardDetailsBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The disbursement capabilities of the card.</summary>
    [JsonProperty("disbursement")]
    public CardDisbursementEligibility? Disbursement { get; set; }
}
