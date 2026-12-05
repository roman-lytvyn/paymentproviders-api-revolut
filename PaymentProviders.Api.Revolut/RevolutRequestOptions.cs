namespace PaymentProviders.Api.Revolut;

/// <summary>Headers of a single call.</summary>
public class RevolutRequestOptions
{
	/// <summary>
	/// <c>Idempotency-Key</c>: repeating a call with the same key does not repeat the operation.
	/// <c>SubscriptionUsages.CreateAsync</c> requires it.
	/// </summary>
	public string? IdempotencyKey { get; set; }

	/// <summary><c>Revolut-Api-Version</c> of this call; overrides <see cref="RevolutApiSettings.ApiVersion"/>.</summary>
	public string? ApiVersion { get; set; }
}
