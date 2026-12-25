namespace PaymentProviders.Api.Revolut;

/// <summary>Connection settings of a <see cref="RevolutApiClient"/>.</summary>
public class RevolutApiSettings
{
	/// <summary>Secret API key of the Merchant API.</summary>
	public string SecretKey { get; set; } = null!;

	/// <summary>Environment the key belongs to. The default is the sandbox.</summary>
	public RevolutEnvironment Environment { get; set; } = RevolutEnvironment.Sandbox;

	/// <summary>Version of the Merchant API, sent as <c>Revolut-Api-Version</c>. The default is the version the models describe.</summary>
	public string ApiVersion { get; set; } = "2026-10-06";

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
