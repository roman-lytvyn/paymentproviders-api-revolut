using Newtonsoft.Json;
using PaymentProviders.Api.Revolut.Models;

namespace PaymentProviders.Api.Revolut.Webhooks;

/// <summary>The body of a webhook. Which identifiers are filled depends on the kind of event.</summary>
[JsonConverter(typeof(RevolutWebhookEventConverter))]
public class RevolutWebhookEvent
{
	/// <seealso cref="WebhookEvents"/>
	[JsonProperty("event")]
	public string? Event { get; set; }

	/// <summary>The ID of the order the event is related to.</summary>
	[JsonProperty("order_id")]
	public string? OrderId { get; set; }

	/// <summary>The information sent during order creation in the <c>merchant_order_data.reference</c> field.</summary>
	[JsonProperty("merchant_order_ext_ref")]
	public string? MerchantOrderExtRef { get; set; }

	/// <summary>The reference of the increment authorisation request. Only present for incremental authorisation events.</summary>
	[JsonProperty("incremental_authorisation_ext_reference")]
	public string? IncrementalAuthorisationExtReference { get; set; }

	/// <summary>The ID of the subscription the event is related to.</summary>
	[JsonProperty("subscription_id")]
	public string? SubscriptionId { get; set; }

	/// <summary>The information sent in the <c>external_reference</c> field when the subscription was created.</summary>
	[JsonProperty("external_reference")]
	public string? ExternalReference { get; set; }

	/// <summary>The ID of the payout the event is related to.</summary>
	[JsonProperty("payout_id")]
	public string? PayoutId { get; set; }

	/// <summary>The ID of the dispute the event is related to.</summary>
	[JsonProperty("dispute_id")]
	public string? DisputeId { get; set; }

	/// <summary>The ID of the disbursement or disbursement refund the event is related to.</summary>
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("reference")]
	public string? Reference { get; set; }

	/// <summary>The ID of the disbursement that was refunded.</summary>
	[JsonProperty("original_disbursement_id")]
	public string? OriginalDisbursementId { get; set; }

	[JsonProperty("original_reference")]
	public string? OriginalReference { get; set; }
}
