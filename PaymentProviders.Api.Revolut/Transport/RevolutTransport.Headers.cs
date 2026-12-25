using System.Net;

namespace PaymentProviders.Api.Revolut.Transport;

internal sealed partial class RevolutTransport
{
	public IDictionary<string, string> Headers(RevolutRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>
		{
			["Revolut-Api-Version"] = requestOptions?.ApiVersion ?? _settings.ApiVersion
		};
		if (requestOptions?.IdempotencyKey != null)
			headers["Idempotency-Key"] = requestOptions.IdempotencyKey;
		return headers;
	}

	private static RevolutError ParseError(string? body, HttpStatusCode status)
	{
		var json = ReadObject(body);
		if (json?["code"] != null || json?["message"] != null)
			return new RevolutError
			{
				Code = json["code"]?.ToString(),
				Message = json["message"]?.ToString(),
				Timestamp = long.TryParse(json["timestamp"]?.ToString(), out var timestamp) ? timestamp : null,
				ErrorId = json["errorId"]?.ToString()
			};

		return new RevolutError { Message = string.IsNullOrWhiteSpace(body) ? status.ToString() : body };
	}

	private static RevolutError Unreadable(string message) => new() { Message = message };
}
