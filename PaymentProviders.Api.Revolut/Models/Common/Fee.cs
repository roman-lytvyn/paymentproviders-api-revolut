using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A fee applied to an order, including its type, amount, and currency.</summary>
public class Fee
{
    /// <summary>The type of the order fee.</summary>
    /// <seealso cref="FeeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The amount of the payment fee (minor currency unit). For example, enter <c>7034</c> for €70.34 in the field.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The currency of the payment fee. ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
