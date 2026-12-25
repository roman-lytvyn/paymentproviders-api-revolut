namespace PaymentProviders.Api.Revolut;

/// <summary>Revolut environment a client talks to.</summary>
public enum RevolutEnvironment
{
	/// <summary>Test environment, <c>https://sandbox-merchant.revolut.com</c>.</summary>
	Sandbox,

	/// <summary>Real money, <c>https://merchant.revolut.com</c>.</summary>
	Live
}
