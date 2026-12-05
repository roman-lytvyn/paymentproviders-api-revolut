using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A webhook object. Unlike the legacy API, <c>signing_secret</c> is included in all webhook responses, not only on creation.</summary>
public class WebhookV2
{
    /// <summary>The ID of the webhook.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Your webhook's URL to which event notifications will be sent. Must be a valid HTTP or HTTPS URL, capable of receiving <c>POST</c> requests. Restrictions: - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space)</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>List of event types that the webhook is configured to listen to. Each event is related to status changes of a specific object in the Merchant API: Object - Event types; <c>Order</c> - <c>ORDER_COMPLETED</c> <c>ORDER_AUTHORISED</c> <c>ORDER_CANCELLED</c> <c>ORDER_FAILED</c> <c>ORDER_INCREMENTAL_AUTHORISATION_AUTHORISED</c> <c>ORDER_INCREMENTAL_AUTHORISATION_DECLINED</c> <c>ORDER_INCREMENTAL_AUTHORISATION_FAILED</c> ; <c>Payment</c> - <c>ORDER_PAYMENT_AUTHENTICATION_CHALLENGED</c> <c>ORDER_PAYMENT_AUTHENTICATED</c> <c>ORDER_PAYMENT_AUTHORISATION_STARTED</c> <c>ORDER_PAYMENT_DECLINED</c> <c>ORDER_PAYMENT_FAILED</c> ; <c>Subscription</c> - <c>SUBSCRIPTION_INITIATED</c> <c>SUBSCRIPTION_FINISHED</c> <c>SUBSCRIPTION_CANCELLED</c> <c>SUBSCRIPTION_OVERDUE</c> ; <c>Payout</c> - <c>PAYOUT_INITIATED</c> <c>PAYOUT_COMPLETED</c> <c>PAYOUT_FAILED</c> ; <c>Dispute</c> - <c>DISPUTE_ACTION_REQUIRED</c> <c>DISPUTE_UNDER_REVIEW</c> <c>DISPUTE_WON</c> <c>DISPUTE_LOST</c> ; <c>Disbursement</c> - <c>DISBURSEMENT_COMPLETED</c> <c>DISBURSEMENT_DECLINED</c> ; <c>Disbursement refund</c> - <c>DISBURSEMENT_REFUND_COMPLETED</c> ;</summary>
    /// <seealso cref="WebhookEvents"/>
    [JsonProperty("events")]
    public List<string>? Events { get; set; }

    /// <summary>The signing secret for the webhook. Use it to verify the signature for the webhook request's payload.</summary>
    [JsonProperty("signing_secret")]
    public string? SigningSecret { get; set; }
}
