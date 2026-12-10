namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>Endpoints no test can call successfully with the account as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>();

		Add(reasons, "Needs an order that a payer paid at the hosted checkout page, which only a browser completes; an API call cannot pay for the payer.",
			"POST /api/orders/{orderId}/capture",
			"POST /api/orders/{orderId}/cancel",
			"POST /api/orders/{orderId}/refund",
			"POST /api/orders/{orderId}/increment-authorisation",
			"POST /api/orders/{orderId}/payment-intents",
			"GET /api/payment-intents/{paymentIntentId}",
			"POST /api/payment-intents/{paymentIntentId}/cancel",
			"GET /api/payments/{paymentId}");

		Add(reasons, "Needs a payment method the customer saved during a completed checkout, which an API call cannot create.",
			"POST /api/orders/{orderId}/payments",
			"GET /api/customers/{customerId}/payment-methods/{paymentMethodId}",
			"PATCH /api/customers/{customerId}/payment-methods/{paymentMethodId}",
			"DELETE /api/customers/{customerId}/payment-methods/{paymentMethodId}");

		Add(reasons, "Disputes exist in the live environment only.",
			"GET /api/disputes",
			"GET /api/disputes/{disputeId}",
			"POST /api/disputes/{disputeId}/accept",
			"POST /api/disputes/{disputeId}/challenge");

		Add(reasons, "Needs a payout or disbursement balance and an account enabled for it, which a sandbox account without settled payments does not have.",
			"POST /api/payouts",
			"GET /api/payouts/{payoutId}",
			"POST /api/disbursements",
			"GET /api/disbursements/{disbursementId}",
			"GET /api/disbursements/refunds/{disbursementRefundId}",
			"POST /api/cards/details");

		Add(reasons, "Needs a subscription plan and a customer with a saved payment method, which only a completed checkout creates.",
			"POST /api/subscription-plans",
			"GET /api/subscription-plans/{subscriptionPlanId}",
			"POST /api/subscriptions",
			"GET /api/subscriptions/{subscriptionId}",
			"PATCH /api/subscriptions/{subscriptionId}",
			"POST /api/subscriptions/{subscriptionId}/change-plan",
			"POST /api/subscriptions/{subscriptionId}/change-renewal-date",
			"POST /api/subscriptions/{subscriptionId}/cancel",
			"GET /api/subscriptions/{subscriptionId}/cycles",
			"GET /api/subscriptions/{subscriptionId}/cycles/{cycleId}",
			"GET /api/subscription-usages",
			"POST /api/subscription-usages",
			"GET /api/subscription-usages/{usageId}",
			"PATCH /api/subscription-usages/{usageId}",
			"DELETE /api/subscription-usages/{usageId}");

		Add(reasons, "Report runs cover settled payments, which a sandbox account without paid orders has none of.",
			"POST /api/report-runs",
			"GET /api/report-runs/{reportRunId}",
			"GET /api/report-runs/{reportRunId}/file");

		Add(reasons, "Needs a domain of the merchant that serves the Apple Pay verification file.",
			"POST /api/apple-pay/domains/register",
			"POST /api/apple-pay/domains/unregister");

		Add(reasons, "Needs a public address that answers the address validation requests of Revolut.",
			"GET /api/synchronous-webhooks",
			"POST /api/synchronous-webhooks",
			"DELETE /api/synchronous-webhooks/{synchronousWebhookId}");

		return reasons;
	}

	private static void Add(Dictionary<string, string> reasons, string reason, params string[] endpoints)
	{
		foreach (var endpoint in endpoints)
			reasons[endpoint] = reason;
	}
}
