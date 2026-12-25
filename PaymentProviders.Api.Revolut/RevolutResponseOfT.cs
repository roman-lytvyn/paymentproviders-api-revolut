namespace PaymentProviders.Api.Revolut;

/// <summary>The outcome of a Revolut call that answers with a body.</summary>
public class RevolutResponse<T> : RevolutResponse
{
	/// <summary>The parsed body of a successful call; empty when Revolut answered without one.</summary>
	public T? Value { get; set; }
}
