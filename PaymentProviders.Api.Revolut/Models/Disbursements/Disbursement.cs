using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A disbursement of funds from your merchant account to a customer's card or Revolut Pay account.</summary>
public class Disbursement
{
    /// <summary>Permanent disbursement ID used for disbursement operations.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The current state of the disbursement. State - Description; <c>pending</c> - The disbursement has been created and is awaiting processing; <c>processing</c> - The disbursement is being processed by Revolut and the card schemes; <c>completed</c> - The disbursement was successfully sent to the destination; <c>declined</c> - The disbursement could not be completed. When present, the <c>reason</c> field explains why;</summary>
    /// <seealso cref="DisbursementState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The time the disbursement was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The time the disbursement was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The reason the disbursement was declined. Only returned when the state is <c>declined</c>. Value - Description; <c>merchant_pocket_not_found</c> - The merchant currency pocket for the disbursement currency was not found; <c>insufficient_funds</c> - The merchant account does not have enough funds for the disbursement currency; <c>high_risk</c> - The disbursement was flagged as high risk; <c>unknown</c> - The disbursement was declined for an unknown reason; <c>technical_error</c> - The disbursement failed due to a technical error; <c>pick_up_card</c> - The card scheme declined the disbursement and requested the card to be picked up; <c>do_not_honour</c> - The card scheme declined the disbursement; <c>invalid_amount</c> - The card scheme rejected the disbursement amount; <c>invalid_card</c> - The card number is invalid; <c>expired_card</c> - The card is expired; <c>transaction_not_allowed_for_cardholder</c> - The cardholder is not allowed to receive this disbursement; <c>restricted_card</c> - The card is restricted and cannot receive disbursements; <c>suspected_fraud</c> - The disbursement is suspected of being fraudulent; <c>issuer_not_available</c> - The card issuer is currently unavailable to authorize the disbursement; <c>withdrawal_frequency_exceeded</c> - The frequency of withdrawals to the card has exceeded the allowed limit; <c>law_violation</c> - The disbursement violates legal regulations; <c>security_violation</c> - The disbursement violates security protocols; <c>invalid_transaction</c> - The disbursement is invalid; <c>new_card_not_unblocked</c> - The new card has not been unblocked by the issuer; <c>rejected_by_customer</c> - The disbursement was rejected by the cardholder;</summary>
    /// <seealso cref="DisbursementDeclineReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The destination the disbursement was sent to. The response shows the actual destination type, even when the disbursement was created with a <c>saved_payment_method</c> destination: a <c>card</c> or the customer's Revolut Pay account. When the destination is a saved payment method, its <c>id</c> is also returned - you can reuse it as the <c>saved_payment_method</c> destination in future disbursement requests.</summary>
    [JsonProperty("destination")]
    public DisbursementDestinationResponse? Destination { get; set; }

    /// <summary>The amount of the disbursement in minor currency units. For example, <c>7034</c> represents €70.34.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>A custom reference for the disbursement, useful for reconciliation. For example, a withdrawal ID from your system.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
