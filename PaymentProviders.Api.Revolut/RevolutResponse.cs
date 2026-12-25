using System.Net;

namespace PaymentProviders.Api.Revolut;

/// <summary>The outcome of one Revolut call. API errors are returned here, not thrown.</summary>
public partial class RevolutResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Revolut returned, when the call failed.</summary>
	public RevolutError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
