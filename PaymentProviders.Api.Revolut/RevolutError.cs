using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut;

/// <summary>The error Revolut returned.</summary>
public class RevolutError
{
	/// <summary>An identifier for the error, for example <c>validation</c> or <c>1005</c>.</summary>
	[JsonProperty("code")]
	public string? Code { get; set; }

	/// <summary>Human-readable text describing what went wrong. Not always present.</summary>
	[JsonProperty("message")]
	public string? Message { get; set; }

	/// <summary>When the error occurred, as a UNIX timestamp in milliseconds.</summary>
	[JsonProperty("timestamp")]
	public long? Timestamp { get; set; }

	/// <summary>A unique identifier for the error instance, to share with Revolut support. Not always present.</summary>
	[JsonProperty("errorId")]
	public string? ErrorId { get; set; }
}
