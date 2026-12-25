using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Represents a payment for an order. For pre-authorised payments, the <c>authorised_amount</c> field tracks the currently authorised amount, which may differ from <c>amount</c> during incremental authorisation processing.</summary>
public class PaymentRetrievalV3
{
    /// <summary>The ID of the associated order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The ID of the payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of the payment.</summary>
    /// <seealso cref="PaymentStateV2"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The reason for a <c>failed</c> or <c>declined</c> payment. A failed or declined payment can result from multiple reasons. To learn more, check our failure reasons.</summary>
    /// <seealso cref="DeclineReasonV2"/>
    [JsonProperty("decline_reason")]
    public string? DeclineReason { get; set; }

    /// <summary>The reason for a <c>failed</c> or <c>declined</c> payment, sent by the financial institution processing the payment.</summary>
    [JsonProperty("bank_message")]
    public string? BankMessage { get; set; }

    /// <summary>The date and time the payment was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the payment was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Temporary token of the payment used to fetch the reward offer during checkout and link user registrations to the given offers. The token is only valid for a limited time.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>The payment amount in minor units (e.g., cents). The value of this field depends on the payment type and state. Payment type - State - Amount value; Standard payment - Any - Total payment amount; Pre-authorised payment - <c>authorisation_started</c> - New amount being authorised (during increment processing); Pre-authorised payment - <c>authorised</c> - Currently authorised amount (equals <c>authorised_amount</c>); For pre-authorised payments, see the <c>authorised_amount</c> field for tracking the currently authorised amount separately.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The currently authorised amount for this payment (in minor units). For pre-authorised payments with incremental authorization: - Initially equals the <c>amount</c> field - Remains unchanged during increment processing - Updates to new amount upon successful increment - Remains at original amount if increment is declined For standard payments, this field may not be present or will equal the <c>amount</c> field.</summary>
    [JsonProperty("authorised_amount")]
    public long? AuthorisedAmount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The amount of the settled payment (minor currency unit). For example, <c>7034</c> stands for €70.34.</summary>
    [JsonProperty("settled_amount")]
    public long? SettledAmount { get; set; }

    /// <summary>The currency of the settled payment. ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("settled_currency")]
    public string? SettledCurrency { get; set; }

    /// <summary>The details of the payment method used to make the payment.</summary>
    [JsonProperty("payment_method")]
    public PaymentMethodV2? PaymentMethod { get; set; }

    /// <summary>Details about the authentication challenge that should be performed to complete the authentication process. For more information about Revolut's 3DS solution, see: 3D Secure overview. Only returned if the payment's state is <c>authentication_challenge</c>.</summary>
    [JsonProperty("authentication_challenge")]
    public AuthenticationChallengeV2? AuthenticationChallenge { get; set; }

    /// <summary>Object containing address details.</summary>
    [JsonProperty("billing_address")]
    public AddressV2? BillingAddress { get; set; }

    /// <summary>The risk level of the card. If the risk level is <c>high</c>, the payment might be declined.</summary>
    /// <seealso cref="PaymentRiskLevel"/>
    [JsonProperty("risk_level")]
    public string? RiskLevel { get; set; }

    /// <summary>The details of the order fee.</summary>
    [JsonProperty("fees")]
    public List<Fee>? Fees { get; set; }

    /// <summary>The person who made the payment. This object is present when an email or phone number is provided during the payment flow. Capturing payer details lets you identify exactly who authorised the charge, reach the right person for receipts or refund queries, and support compliance or fraud-review workflows where the paying identity matters.</summary>
    [JsonProperty("payer")]
    public Payer? Payer { get; set; }
}
