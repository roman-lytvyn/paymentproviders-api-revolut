using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The card or saved payment method to evaluate for disbursements.</summary>
public class CardDetailsRequest
{
    /// <summary>The type of the evaluated destination.</summary>
    /// <seealso cref="CardDetailsRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The card number (PAN) when <c>type</c> is <c>card</c>, or the saved payment method ID when <c>type</c> is <c>saved_payment_method</c>.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
