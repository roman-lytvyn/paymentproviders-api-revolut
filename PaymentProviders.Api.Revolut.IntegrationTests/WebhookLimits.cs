using System.Reflection;
using PaymentProviders.Api.Revolut.Models;

namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>
/// The event types of <see cref="WebhookEvents"/> no test can have delivered, each with the reason. Only the events an
/// order can cause without a payer completing a checkout are delivered for real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	/// <summary>The events the delivery tests receive.</summary>
	public static IReadOnlyCollection<string> Delivered { get; } = new[] { WebhookEvents.OrderCancelled };

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();
		foreach (var type in LibraryEvents().Except(Delivered))
			reasons[type] = Reason(type);
		return reasons;
	}

	private static string Reason(string type)
	{
		if (type.StartsWith("DISPUTE", StringComparison.Ordinal))
			return "Disputes exist in the live environment only.";
		if (type.StartsWith("SUBSCRIPTION", StringComparison.Ordinal))
			return "Follows a subscription, which needs a payment method saved during a completed checkout.";
		if (type.StartsWith("PAYOUT", StringComparison.Ordinal) || type.StartsWith("DISBURSEMENT", StringComparison.Ordinal))
			return "Follows a payout or disbursement, which needs settled payments.";
		return "Follows a payment that a payer makes at the hosted checkout page, which only a browser completes.";
	}

	/// <summary>Every event constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryEvents() =>
		typeof(WebhookEvents).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
