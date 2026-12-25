using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The disbursement capabilities of the card.</summary>
public class CardDisbursementEligibility
{
    /// <summary>Whether the card issuer supports fast funds. When <c>true</c>, disbursements to the card can arrive within minutes rather than days.</summary>
    [JsonProperty("fast_funds")]
    public bool? FastFunds { get; set; }

    /// <summary>Whether the card can receive disbursements.</summary>
    [JsonProperty("eligible")]
    public bool? Eligible { get; set; }
}
