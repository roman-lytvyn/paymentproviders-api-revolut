namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>Calls of the resources a sandbox account can exercise without a payer completing a checkout.</summary>
public class ResourceTests : TestsBase
{
	[Test]
	public async Task Order_CanBeCreatedReadUpdatedAndListed()
	{
		var created = await CreateOrderAsync();
		Assert.That(created.State, Is.EqualTo(OrderState.Pending));

		var read = Ok(await Api.Orders.GetAsync(created.Id!));
		Assert.That(read.Amount, Is.EqualTo(1000));

		var updated = Ok(await Api.Orders.UpdateAsync(created.Id!, new OrderUpdateV8 { Description = "Updated" }));
		Assert.That(updated.Description, Is.EqualTo("Updated"));

		var listed = Ok(await Api.Orders.ListAsync(new OrdersListOptions { Limit = 5 }));
		Assert.That(listed.Orders, Is.Not.Null);

		Ok(await Api.Orders.ListPaymentsAsync(created.Id!));
	}

	[Test]
	public async Task Order_ThatIsNotPaid_CannotBeCaptured()
	{
		var order = await CreateOrderAsync(CaptureModeV2.Manual);

		Refused(await Api.Orders.CaptureAsync(order.Id!, new OrderCaptureV2 { Amount = 1000 }));
	}

	[Test]
	public async Task UnknownOrder_IsRefused()
	{
		Refused(await Api.Orders.GetAsync("00000000-0000-0000-0000-000000000000"));
	}

	[Test]
	public async Task Customer_CanBeCreatedReadUpdatedListedAndDeleted()
	{
		var id = await CreateCustomerAsync();

		Assert.That(Ok(await Api.Customers.GetAsync(id)).Id, Is.EqualTo(id));
		Assert.That(Ok(await Api.Customers.UpdateAsync(id, new CustomerUpdateV2 { FullName = "John Doe" })).FullName, Is.EqualTo("John Doe"));
		Ok(await Api.Customers.ListAsync(new CustomersListOptions { Limit = 5 }));
		Ok(await Api.Customers.ListPaymentMethodsAsync(id));

		var deleted = await Api.Customers.DeleteAsync(id);
		Assert.That(deleted.IsSuccess, Is.True, Describe(deleted));
	}

	[Test]
	public async Task Webhook_CanBeCreatedReadUpdatedRotatedAndDeleted()
	{
		var created = Ok(await Api.Webhooks.CreateAsync(new WebhookCreation
		{
			Url = $"https://example.com/{Unique("hook")}",
			Events = new List<string> { WebhookEvents.OrderCompleted }
		}));
		try
		{
			Assert.That(created.SigningSecret, Is.Not.Empty);
			Assert.That(Ok(await Api.Webhooks.GetAsync(created.Id!)).Id, Is.EqualTo(created.Id));
			Assert.That(Ok(await Api.Webhooks.ListAsync()).Webhooks!.Select(hook => hook.Id), Does.Contain(created.Id));
			Ok(await Api.Webhooks.UpdateAsync(created.Id!, new WebhookUpdate { Events = new List<string> { WebhookEvents.OrderAuthorised } }));
			Ok(await Api.Webhooks.RotateSigningSecretAsync(created.Id!, new WebhooksRotateSigningSecretRequest()));
		}
		finally
		{
			await Api.Webhooks.DeleteAsync(created.Id!);
		}
	}

	[Test]
	public async Task Location_CanBeCreatedReadUpdatedListedAndDeleted()
	{
		var created = Ok(await Api.Locations.CreateAsync(new LocationCreation
		{
			Name = Unique("shop"),
			Type = LocationType.Online,
			Details = new LocationCreationDetails { Domain = "example.com" }
		}));
		try
		{
			Assert.That(Ok(await Api.Locations.GetAsync(created.Id!)).Id, Is.EqualTo(created.Id));
			Ok(await Api.Locations.UpdateAsync(created.Id!, new LocationUpdate { Name = Unique("renamed") }));
			Ok(await Api.Locations.ListAsync());
		}
		finally
		{
			await Api.Locations.DeleteAsync(created.Id!);
		}
	}

	[Test]
	public async Task Lists_AreAnsweredForAnAccountWithoutData()
	{
		Ok(await Api.Payouts.ListAsync());
		Ok(await Api.Disbursements.ListAsync());
		Ok(await Api.Subscriptions.ListAsync());
		Ok(await Api.SubscriptionPlans.ListAsync());
		Ok(await Api.Terminals.ListAsync());
	}
}
