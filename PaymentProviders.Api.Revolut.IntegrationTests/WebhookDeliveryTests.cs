using PaymentProviders.Api.Revolut.Webhooks;

namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>
/// Real webhooks Revolut sends for the orders the tests create. A webhook is registered for the address of the webhook
/// inbox, see <see cref="WebhookInbox"/>, and removed afterwards. Skipped when no inbox is configured. Every delivery is
/// checked against its signature as well as read.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private WebhookInbox _inbox = null!;
	private WebhookV2? _webhook;

	[SetUp]
	public async Task Register()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");
		_ = Api;
		_inbox = await WebhookInbox.ConnectAsync("revolut");
		_webhook = Ok(await Api.Webhooks.CreateAsync(new WebhookCreation
		{
			Url = _inbox.Url,
			Events = WebhookLimits.Delivered.ToList()
		}));
	}

	[TearDown]
	public async Task Unregister()
	{
		if (_webhook?.Id != null)
			await Api.Webhooks.DeleteAsync(_webhook.Id);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task CancelledOrder_SendsOrderCancelled()
	{
		var order = await CreateOrderAsync();
		var cancelled = await Api.Orders.CancelAsync(order.Id!);
		Assert.That(cancelled.IsSuccess, Is.True, Describe(cancelled));

		var delivery = await _inbox.WaitForAsync(candidate => Find(candidate.Text, order.Id!) != null, Delivery, $"{WebhookEvents.OrderCancelled} of {order.Id}");

		var verifier = new RevolutWebhookVerifier(_webhook!.SigningSecret!);
		Assert.That(verifier.Verify(delivery.Header("Revolut-Signature"), delivery.Header("Revolut-Request-Timestamp"), delivery.Text), Is.True,
			"The signature of the delivery does not match.");
		Assert.That(Find(delivery.Text, order.Id!)!.Event, Is.EqualTo(WebhookEvents.OrderCancelled));
	}

	private static RevolutWebhookEvent? Find(string body, string orderId)
	{
		try
		{
			var received = RevolutWebhookVerifier.Parse(body);
			return received.OrderId == orderId ? received : null;
		}
		catch (Exception ex) when (ex is Newtonsoft.Json.JsonException or ArgumentException)
		{
			return null;
		}
	}
}
