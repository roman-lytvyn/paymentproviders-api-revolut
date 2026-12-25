using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The details of the disbursement to create.</summary>
public class DisbursementCreation
{
    /// <summary>The amount of the disbursement in minor currency units. For example, <c>7034</c> represents €70.34.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The destination of the disbursement: the details of a card, provided as raw card details or through the customer's Apple Pay or Google Pay wallet, or a payment method previously saved with Revolut. Use the <c>type</c> field to determine the destination variant.</summary>
    [JsonProperty("destination")]
    public DisbursementDestination? Destination { get; set; }

    /// <summary>The customer to disburse funds to. Use the <c>type</c> field to determine the customer variant. Required when the destination card is saved with <c>save: true</c> or when the destination is a saved payment method.</summary>
    [JsonProperty("customer")]
    public DisbursementCustomer? Customer { get; set; }

    /// <summary>A custom reference for the disbursement, useful for reconciliation. For example, a withdrawal ID from your system.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The ID of the customer's original payment, processed with Revolut, that links this disbursement to the customer's deposit.</summary>
    [JsonProperty("initial_payment_id")]
    public string? InitialPaymentId { get; set; }
}
