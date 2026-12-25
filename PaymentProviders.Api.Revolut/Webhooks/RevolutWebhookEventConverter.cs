using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Revolut.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="RevolutWebhookEvent"/>; an identifier that arrives as a number is kept as text.</summary>
internal sealed class RevolutWebhookEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(RevolutWebhookEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		reader.DateParseHandling = DateParseHandling.None;
		var json = JObject.Load(reader);
		return new RevolutWebhookEvent
		{
			Event = Text(json["event"]),
			OrderId = Text(json["order_id"]),
			MerchantOrderExtRef = Text(json["merchant_order_ext_ref"]),
			IncrementalAuthorisationExtReference = Text(json["incremental_authorisation_ext_reference"]),
			SubscriptionId = Text(json["subscription_id"]),
			ExternalReference = Text(json["external_reference"]),
			PayoutId = Text(json["payout_id"]),
			DisputeId = Text(json["dispute_id"]),
			Id = Text(json["id"]),
			Reference = Text(json["reference"]),
			OriginalDisbursementId = Text(json["original_disbursement_id"]),
			OriginalReference = Text(json["original_reference"])
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	private static string? Text(JToken? token) =>
		token == null || token.Type == JTokenType.Null ? null : token.Type == JTokenType.String ? (string?)token : token.ToString(Formatting.None);
}
