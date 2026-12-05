using System.Net;
using PaymentProviders.Api.Revolut.Models;

namespace PaymentProviders.Api.Revolut.UnitTests;

public class RequestTests
{
	[Test]
	public async Task LiveEnvironmentUsesTheLiveAddress()
	{
		var stub = new StubHandler();
		var revolut = new RevolutApiClient(
			new RevolutApiSettings { SecretKey = "live-key", Environment = RevolutEnvironment.Live }, innerHandler: stub);

		await revolut.Orders.GetAsync("order-1");

		Assert.That(stub.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo("https://merchant.revolut.com/api/orders/order-1"));
	}

	[Test]
	public async Task SendsTheBodyUnderRevolutNames()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.CreateAsync(new OrderCreationV8 { Amount = 500, Currency = "GBP" });

		Assert.That(stub.Bodies[0], Is.EqualTo("""{"amount":500,"currency":"GBP"}"""));
	}

	[Test]
	public async Task SendsTheHeadersOfTheCall()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.RefundAsync("order-1",
			requestOptions: new RevolutRequestOptions { IdempotencyKey = "refund-1", ApiVersion = "2025-12-04" });

		Assert.That(stub.Requests[0].Headers.GetValues("Idempotency-Key"), Is.EqualTo(new[] { "refund-1" }));
		Assert.That(stub.Requests[0].Headers.GetValues("Revolut-Api-Version"), Is.EqualTo(new[] { "2025-12-04" }));
	}

	[Test]
	public async Task RepeatsAQueryParameterForEachValue()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "[]"));

		await stub.Client().Disputes.ListAsync(new DisputesListOptions
		{
			Limit = 5,
			State = new[] { DisputesListState.NeedsResponse, DisputesListState.Won }
		});

		Assert.That(stub.Requests[0].RequestUri!.Query, Is.EqualTo("?limit=5&state=needs_response&state=won"));
	}

	[Test]
	public async Task UploadsEvidenceAsAFile()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, """{"id":"evidence-1"}"""));

		var response = await stub.Client().Disputes.UploadEvidenceAsync("dispute-1",
			new RevolutFile(new MemoryStream("proof"u8.ToArray()), "receipt.pdf"));

		Assert.That(response.Value!.Id, Is.EqualTo("evidence-1"));
		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/api/disputes/dispute-1/evidences"));
		Assert.That(stub.ContentTypes[0], Does.StartWith("multipart/form-data"));
		Assert.That(stub.Bodies[0], Does.Contain("name=file").And.Contain("application/pdf").And.Contain("proof"));
	}
}
