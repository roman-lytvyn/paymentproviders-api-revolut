using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Webhooks;

namespace PaymentProviders.Api.Revolut.UnitTests;

public class WebhookTests
{
	private const string Secret = "wsk_test_secret";
	private const string Body = """{"event":"ORDER_COMPLETED","order_id":"order-1","merchant_order_ext_ref":"shop-1"}""";

	private readonly RevolutWebhookVerifier _verifier = new(Secret);

	private static string Now(TimeSpan offset = default) => DateTimeOffset.UtcNow.Add(offset).ToUnixTimeMilliseconds().ToString();

	private static string Sign(string timestamp, string body, string secret = Secret)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		return "v1=" + Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes($"v1.{timestamp}.{body}"))).ToLowerInvariant();
	}

	[Test]
	public void AcceptsAGenuineWebhook()
	{
		var timestamp = Now();

		Assert.That(_verifier.Verify(Sign(timestamp, Body), timestamp, Body), Is.True);
	}

	[Test]
	public void AcceptsAnyOfTheSignaturesWhileTheSecretIsRotated()
	{
		var timestamp = Now();
		var signature = $"{Sign(timestamp, Body, "wsk_other")},{Sign(timestamp, Body)}";

		Assert.That(_verifier.Verify(signature, timestamp, Body), Is.True);
	}

	[Test]
	public void RejectsAChangedBody()
	{
		var timestamp = Now();

		Assert.That(_verifier.Verify(Sign(timestamp, Body), timestamp, Body.Replace("order-1", "order-2")), Is.False);
	}

	[Test]
	public void RejectsAnOldWebhook()
	{
		var timestamp = Now(TimeSpan.FromMinutes(-6));

		Assert.That(_verifier.Verify(Sign(timestamp, Body), timestamp, Body), Is.False);
	}

	[TestCase(null, "1")]
	[TestCase("v1=00", null)]
	[TestCase("v1=00", "not-a-number")]
	public void RejectsMissingHeaders(string? signature, string? timestamp) =>
		Assert.That(_verifier.Verify(signature, timestamp, Body), Is.False);

	[Test]
	public void ReadsTheEvent()
	{
		var notification = RevolutWebhookVerifier.Parse(Body);

		Assert.That(notification.Event, Is.EqualTo(WebhookEvents.OrderCompleted));
		Assert.That(notification.OrderId, Is.EqualTo("order-1"));
		Assert.That(notification.MerchantOrderExtRef, Is.EqualTo("shop-1"));
	}

	[Test]
	public void ReadsAnIdentifierThatArrivesAsANumber()
	{
		var notification = RevolutWebhookVerifier.Parse("""{"event":"PAYOUT_INITIATED","payout_id":42,"id":null}""");

		Assert.That(notification.PayoutId, Is.EqualTo("42"));
		Assert.That(notification.Id, Is.Null);
	}

	[Test]
	public void RejectsABodyWithoutAnEvent() =>
		Assert.Throws<ArgumentException>(() => RevolutWebhookVerifier.Parse("null"));
}
