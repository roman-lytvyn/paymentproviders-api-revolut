namespace PaymentProviders.Api.Revolut.UnitTests;

public static class TestClient
{
	public static RevolutApiClient Client(this StubHandler stub) =>
		new(new RevolutApiSettings { SecretKey = "test-key" }, innerHandler: stub);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.Headers.Authorization!.ToString(), Is.EqualTo("Bearer test-key"));
		Assert.That(request.Headers.GetValues("Revolut-Api-Version"), Is.EqualTo(new[] { "2026-10-06" }));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("sandbox-merchant.revolut.com"));
	}
}
