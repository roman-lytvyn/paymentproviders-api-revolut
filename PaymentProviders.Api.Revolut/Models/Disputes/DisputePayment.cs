using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing the details of the original payment associated with the dispute.</summary>
public class DisputePayment
{
    /// <summary>The ID of the original payment that was disputed.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the order linked to the original disputed payment.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>ISO 8601 date and time when the original disputed payment was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Acquirer Reference Number (ARN) of the original payment. Only returned for payments made by a card.</summary>
    [JsonProperty("arn")]
    public string? Arn { get; set; }

    /// <summary>Amount of the original payment expressed in minor currency units, according to the ISO 4217 standard. For example, <c>7034</c> in <c>EUR</c> corresponds to €70.34. Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Payment method used for the original payment. Use the <c>type</c> field to determine the specific payment method variant.</summary>
    [JsonProperty("payment_method")]
    public DisputePaymentMethod? PaymentMethod { get; set; }
}
