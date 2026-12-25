using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for creating a payment intent to push to a terminal.</summary>
public class PaymentIntentCreation
{
    /// <summary>The payment amount expressed in minor currency units, according to the ISO 4217 standard. For example, <c>7034</c> in <c>EUR</c> corresponds to €70.34. Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The unique identifier of the terminal.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
