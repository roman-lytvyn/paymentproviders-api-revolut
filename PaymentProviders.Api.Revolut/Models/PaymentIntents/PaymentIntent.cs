using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Represents a payment intent that has been pushed to a Revolut Terminal device. When the payment intent reaches <c>completed</c> state, it includes a <c>payment_id</c> that can be used to retrieve the final payment status.</summary>
public class PaymentIntent
{
    /// <summary>The unique identifier of the payment intent.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The current state of the payment intent. State - Description; <c>pending</c> - Payment intent created and sent to terminal, customer has not yet started interacting; <c>processing</c> - Customer is actively interacting with the terminal (e.g., inserting card, entering PIN); <c>completed</c> - Payment authorization is complete, includes a <c>payment_id</c> in the response; <c>cancelled</c> - Payment intent was cancelled (by system or customer); <c>failed</c> - Payment intent failed due to technical issues (timeout, terminal unavailable, network error);</summary>
    /// <seealso cref="PaymentIntentState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The unique identifier of the terminal.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>Permanent order ID used to retrieve, capture, cancel, or refund an order after authorization.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The ID of the payment.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The payment amount expressed in minor currency units, according to the ISO 4217 standard. For example, <c>7034</c> in <c>EUR</c> corresponds to €70.34. Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The date and time the payment intent was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the payment intent was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
