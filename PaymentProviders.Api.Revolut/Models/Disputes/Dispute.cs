using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A dispute raised against a payment, including its state, reason, amount, and associated payment details.</summary>
public class Dispute
{
    /// <summary>Unique identifier of the dispute.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Represents the state of the dispute. It indicates either the final outcome of the dispute or if further action is required. Parameter value - Description; <c>needs_response</c> - Indicates that the dispute requires a response or action from the merchant; <c>under_review</c> - Indicates that the dispute is currently under review, and the outcome is pending; <c>won</c> - Indicates that the dispute has been resolved in favor of the merchant; <c>lost</c> - Indicates that the dispute has been resolved against the merchant;</summary>
    /// <seealso cref="DisputeState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Provides additional granularity about the dispute state. It details the progression of the dispute process, showing the current stage or phase. Parameter value - Description; <c>new</c> - The dispute has been recently created and is in the initial phase, awaiting further processing; <c>lost_expired</c> - The dispute has been lost due to expiration, likely because the merchant did not respond within the required timeframe; <c>pre_arbitration</c> - The dispute is in the pre-arbitration phase, where preliminary evidence is being gathered before a formal arbitration process; <c>won_pre_arbitration</c> - The merchant secured a win during the pre-arbitration phase based on the evidence provided; <c>lost_pre_arbitration</c> - The dispute was lost during the pre-arbitration phase, indicating that the preliminary review did not favor the merchant; <c>lost_accepted</c> - The loss has been accepted as final, implying that no further contestation is likely or needed; <c>arbitration</c> - The dispute has escalated to the arbitration stage, where a neutral third party is reviewing the evidence; <c>won_arbitration</c> - The merchant won the dispute during the arbitration process; <c>lost_arbitration</c> - The merchant lost the dispute during the arbitration process;</summary>
    /// <seealso cref="DisputeSubstate"/>
    [JsonProperty("substate")]
    public string? Substate { get; set; }

    /// <summary>ISO 8601 date and time when the dispute was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>ISO 8601 date and time when the dispute was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>ISO 8601 date and time until when the merchant needs to respond to the dispute. The response time by default is 15 days after the dispute is created. If no response is provided by this date, the dispute transitions to: - <c>state: lost</c> - <c>substate: lost_expired</c></summary>
    [JsonProperty("response_due_date")]
    public string? ResponseDueDate { get; set; }

    /// <summary>Dispute reason code from the payment scheme, following standard formats defined by individual providers. For complete, official lists of dispute codes, see: - Visa: Visa Core Rules and Visa Product and Service Rules - Mastercard: Chargeback Guide - Merchant Edition - American Express: Chargeback Codes</summary>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>Provides a human-readable explanation for the dispute reason codes.</summary>
    [JsonProperty("reason_description")]
    public string? ReasonDescription { get; set; }

    /// <summary>Disputed amount expressed in minor currency units, according to the ISO 4217 standard. For example, <c>7034</c> in <c>EUR</c> corresponds to €70.34. Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Object containing the details of the original payment associated with the dispute.</summary>
    [JsonProperty("payment")]
    public DisputePayment? Payment { get; set; }
}
