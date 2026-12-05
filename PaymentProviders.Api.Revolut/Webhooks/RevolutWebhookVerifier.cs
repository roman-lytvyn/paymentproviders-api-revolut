using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Webhooks;

/// <summary>
/// Checks that a webhook comes from Revolut: <c>Revolut-Signature</c> holds <c>v1=</c> followed by the HMAC-SHA256 of
/// <c>v1.{Revolut-Request-Timestamp}.{raw body}</c>, keyed with the signing secret of the webhook.
/// </summary>
public class RevolutWebhookVerifier
{
	private readonly byte[] _key;
	private readonly TimeSpan _tolerance;

	/// <param name="signingSecret"><c>signing_secret</c> of the webhook.</param>
	/// <param name="tolerance">How far the timestamp may be from the current time; five minutes when omitted.</param>
	public RevolutWebhookVerifier(string signingSecret, TimeSpan? tolerance = null)
	{
		if (string.IsNullOrWhiteSpace(signingSecret))
			throw new ArgumentException("Signing secret is required.", nameof(signingSecret));

		_key = Encoding.UTF8.GetBytes(signingSecret);
		_tolerance = tolerance ?? TimeSpan.FromMinutes(5);
	}

	/// <param name="signature">Value of the <c>Revolut-Signature</c> header. While a secret is rotated it lists several signatures.</param>
	/// <param name="timestamp">Value of the <c>Revolut-Request-Timestamp</c> header, in milliseconds.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? timestamp, string? body)
	{
		if (string.IsNullOrEmpty(signature) || body == null)
			return false;
		if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var milliseconds))
			return false;
		var age = (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - milliseconds;
		if (Math.Abs(age) > _tolerance.TotalMilliseconds)
			return false;

		var expected = Sign($"v1.{timestamp}.{body}");
		return signature!.Split(',').Any(candidate => FixedTimeEquals(candidate.Trim(), expected));
	}

	/// <summary>Reads the event of a verified webhook.</summary>
	public static RevolutWebhookEvent Parse(string body) =>
		JsonConvert.DeserializeObject<RevolutWebhookEvent>(body, RevolutTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no event.", nameof(body));

	private string Sign(string payload)
	{
		using var hmac = new HMACSHA256(_key);
		var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
		return "v1=" + BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
	}

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
