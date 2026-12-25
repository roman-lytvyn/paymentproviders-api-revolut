using System.Text.Json;

namespace PaymentProviders.Api.Revolut.IntegrationTests;

/// <summary>
/// Settings of the Revolut sandbox account the integration tests run against. Each value comes from an environment
/// variable, with a JSON key file as the fallback. The file is named by <c>REVOLUT_KEY_FILE</c> and holds the
/// members named in brackets:
/// <list type="bullet">
/// <item><c>REVOLUT_API_KEY</c> [<c>apiKey</c>] - the secret key of the Merchant API of a Revolut sandbox account.</item>
/// </list>
/// </summary>
public static class RevolutTestConfig
{
	public static string? ApiKey => Read("REVOLUT_API_KEY", "apiKey");

	public static bool IsComplete => ApiKey != null;

	private static string? Read(string variable, string member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value))
			value = FromFile(member);
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static string? FromFile(string member)
	{
		var path = Environment.GetEnvironmentVariable("REVOLUT_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			return null;

		var text = File.ReadAllText(path);
		if (string.IsNullOrWhiteSpace(text))
			return null;

		using var document = JsonDocument.Parse(text);
		if (document.RootElement.ValueKind != JsonValueKind.Object)
			return null;
		foreach (var property in document.RootElement.EnumerateObject())
			if (string.Equals(property.Name, member, StringComparison.OrdinalIgnoreCase) && property.Value.ValueKind == JsonValueKind.String)
				return property.Value.GetString();
		return null;
	}
}
