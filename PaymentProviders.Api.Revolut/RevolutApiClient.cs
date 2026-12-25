using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut;

/// <summary>
/// Entry point of the Revolut Merchant API. Each resource is a property with its operations; every call returns a
/// <see cref="RevolutResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class RevolutApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Key, environment and client options.</param>
	/// <param name="logger">Receives every request and response, including the key.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public RevolutApiClient(RevolutApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.SecretKey))
			throw new ArgumentException("SecretKey is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler)
		{
			BaseAddress = new Uri(settings.Environment == RevolutEnvironment.Live
				? "https://merchant.revolut.com"
				: "https://sandbox-merchant.revolut.com")
		};
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Revolut", typeof(RevolutApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.SecretKey);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new RevolutTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the sandbox, or for the live environment when asked to.</summary>
	public static RevolutApiClient Create(string secretKey, RevolutEnvironment environment = RevolutEnvironment.Sandbox) =>
		new(new RevolutApiSettings { SecretKey = secretKey, Environment = environment });
}
