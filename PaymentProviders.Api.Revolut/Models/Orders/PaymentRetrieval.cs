using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A payment object retrieved from the API, including its method, amount, state, and optional authentication challenge.</summary>
public class PaymentRetrieval
{
    /// <summary>The ID of the payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Permanent order ID used to retrieve, capture, cancel, or refund an order after authorization.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The payment method used to pay for the order.</summary>
    [JsonProperty("payment_method")]
    public PaymentRetrievalPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Temporary token of the payment used to fetch the reward offer during checkout and link user registrations to the given offers. The token is only valid for a limited time.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>The payment amount in minor units (e.g., cents). The value of this field depends on the payment type and state. Payment type - State - Amount value; Standard payment - Any - Total payment amount; Pre-authorised payment - <c>authorisation_started</c> - New amount being authorised (during increment processing); Pre-authorised payment - <c>authorised</c> - Currently authorised amount (equals <c>authorised_amount</c>); For pre-authorised payments, see the <c>authorised_amount</c> field for tracking the currently authorised amount separately.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The status of the payment.</summary>
    /// <seealso cref="PaymentStateV2"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The reason for a <c>failed</c> or <c>declined</c> payment. A failed or declined payment can result from multiple reasons. To learn more, check our failure reasons.</summary>
    /// <seealso cref="DeclineReasonV2"/>
    [JsonProperty("decline_reason")]
    public string? DeclineReason { get; set; }

    /// <summary>Details about the authentication challenge that should be performed to complete the authentication process. For more information about Revolut's 3DS solution, see: 3D Secure overview. Only returned if the payment's state is <c>authentication_challenge</c>.</summary>
    [JsonProperty("authentication_challenge")]
    public AuthenticationChallenge? AuthenticationChallenge { get; set; }
}
