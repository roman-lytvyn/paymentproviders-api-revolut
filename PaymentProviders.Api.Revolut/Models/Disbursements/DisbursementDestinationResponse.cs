using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The destination the disbursement was sent to. The response shows the actual destination type, even when the disbursement was created with a <c>saved_payment_method</c> destination: a <c>card</c> or the customer's Revolut Pay account. When the destination is a saved payment method, its <c>id</c> is also returned - you can reuse it as the <c>saved_payment_method</c> destination in future disbursement requests.</summary>
public class DisbursementDestinationResponse
{
    /// <summary>The type of the destination the disbursement was sent to. Destination type - Description; <c>apple_pay</c> - The disbursement was sent to an Apple Pay Device Primary Account Number (DPAN); <c>card</c> - The disbursement was sent to a card; <c>google_pay</c> - The disbursement was sent to a Google Pay Device Primary Account Number (DPAN) or FPAN (Funding Primary Account Number); <c>revolut_pay</c> - The disbursement was sent to the customer's Revolut Pay account;</summary>
    /// <seealso cref="DisbursementDestinationResponseType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Unique identifier for the payment method.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The last four digits of the payment card number.</summary>
    [JsonProperty("last_four")]
    public string? LastFour { get; set; }
}
