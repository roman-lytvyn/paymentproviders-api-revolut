namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of this incremental authorization attempt. State - Description; <c>pending</c> - Increment registered in system, not yet submitted to card network; <c>processing</c> - Increment is being processed by card network; <c>authorised</c> - Increment was successfully authorised; <c>declined</c> - Increment was declined by card issuer; <c>failed</c> - Increment failed due to technical error (not an issuer decline);</summary>
public static class IncrementalAuthorisationState
{
    public const string Pending = "pending";

    public const string Processing = "processing";

    public const string Authorised = "authorised";

    public const string Declined = "declined";

    public const string Failed = "failed";
}
