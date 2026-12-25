namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Revolut sandbox with the secret key of a sandbox account. They are
/// skipped (not failed) when no key is configured, see <see cref="RevolutTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static RevolutApiClient? _client;

	/// <summary>A client whose requests are counted in the endpoint report.</summary>
	protected static RevolutApiClient Api
	{
		get
		{
			if (!RevolutTestConfig.IsComplete)
				Assert.Ignore("Set REVOLUT_API_KEY (or REVOLUT_KEY_FILE) to the secret key of a Revolut sandbox account to run the integration tests.");

			return _client ??= new RevolutApiClient(new RevolutApiSettings
			{
				SecretKey = RevolutTestConfig.ApiKey!,
				Environment = RevolutEnvironment.Sandbox,
				Timeout = TimeSpan.FromSeconds(60)
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless Revolut accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(RevolutResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Revolut refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(RevolutResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>The status and error of a response, for assertion messages.</summary>
	protected static string Describe(RevolutResponse response) =>
		$"{(int)response.StatusCode}: {response.Error?.Code} {response.Error?.Message}";

	/// <summary>A value that no earlier run has used.</summary>
	protected static string Unique(string prefix) => $"{prefix}-{DateTime.UtcNow:yyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6]}";

	/// <summary>Creates an order of a few pounds and returns it.</summary>
	protected static async Task<OrderV8> CreateOrderAsync(string? captureMode = null) =>
		Ok(await Api.Orders.CreateAsync(new OrderCreationV8
		{
			Amount = 1000,
			Currency = "GBP",
			CaptureMode = captureMode,
			MerchantOrderData = new MerchantOrderDataV2 { Reference = Unique("order") }
		}));

	/// <summary>Creates a customer and returns its id.</summary>
	protected static async Task<string> CreateCustomerAsync() =>
		Ok(await Api.Customers.CreateAsync(new CustomerCreationV2
		{
			FullName = "Jane Doe",
			Email = $"jane.doe.{Guid.NewGuid().ToString("N")[..8]}@example.com"
		})).Id!;
}
