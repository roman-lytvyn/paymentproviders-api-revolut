using System.Globalization;

namespace PaymentProviders.Api.Revolut.Transport;

/// <summary>Collects the query parameters that have a value.</summary>
internal sealed class RevolutQuery
{
	private RevolutQuery(IDictionary<string, object> values) => Values = values;

	public IDictionary<string, object> Values { get; }

	public static RevolutQuery From(IDictionary<string, object>? source) =>
		new(source == null ? new Dictionary<string, object>() : new Dictionary<string, object>(source));

	public RevolutQuery Add(string name, string? value)
	{
		if (value != null)
			Values[name] = value;
		return this;
	}

	public RevolutQuery Add(string name, long? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public RevolutQuery Add(string name, decimal? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public RevolutQuery Add(string name, bool? value) => Add(name, value == null ? null : value.Value ? "true" : "false");

	/// <summary>A list that repeats the parameter.</summary>
	public RevolutQuery AddEach(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		if (list is { Length: > 0 })
			Values[name] = list;
		return this;
	}

	/// <summary>A list sent as one comma separated value.</summary>
	public RevolutQuery AddJoined(string name, IEnumerable<string>? values)
	{
		var list = values?.ToArray();
		return list is { Length: > 0 } ? Add(name, string.Join(",", list)) : this;
	}
}
