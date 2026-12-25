using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The destination of the disbursement: the details of a card, provided as raw card details or through the customer's Apple Pay or Google Pay wallet, or a payment method previously saved with Revolut. Use the <c>type</c> field to determine the destination variant.</summary>
public class DisbursementDestination
{
    /// <summary>The type of the disbursement destination.</summary>
    /// <seealso cref="DisbursementDestinationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The Apple Pay Device Primary Account Number (DPAN).</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The expiry month of the payment card.</summary>
    [JsonProperty("expiry_month")]
    public long? ExpiryMonth { get; set; }

    /// <summary>The expiry year of the payment card.</summary>
    [JsonProperty("expiry_year")]
    public long? ExpiryYear { get; set; }

    /// <summary>The name of the cardholder as it appears on the card.</summary>
    [JsonProperty("cardholder_name")]
    public string? CardholderName { get; set; }

    /// <summary>The billing address associated with the payment method.</summary>
    [JsonProperty("billing_address")]
    public BillingAddress? BillingAddress { get; set; }

    /// <summary>The card verification value.</summary>
    [JsonProperty("cvv")]
    public string? Cvv { get; set; }

    /// <summary>Whether to save the card as a payment method for future disbursements. Defaults to <c>false</c>. If <c>true</c>, the <c>customer</c> object is required.</summary>
    [JsonProperty("save")]
    public bool? Save { get; set; }

    /// <summary>The ID of the payment method saved for the customer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
