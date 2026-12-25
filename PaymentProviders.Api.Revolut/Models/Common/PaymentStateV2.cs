namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The status of the payment.</summary>
public static class PaymentStateV2
{
    public const string Pending = "pending";

    public const string AuthenticationChallenge = "authentication_challenge";

    public const string AuthenticationVerified = "authentication_verified";

    public const string AuthorisationStarted = "authorisation_started";

    public const string AuthorisationPassed = "authorisation_passed";

    public const string Authorised = "authorised";

    public const string CaptureStarted = "capture_started";

    public const string Captured = "captured";

    public const string RefundValidated = "refund_validated";

    public const string RefundStarted = "refund_started";

    public const string CancellationStarted = "cancellation_started";

    public const string Declining = "declining";

    public const string Completing = "completing";

    public const string Cancelling = "cancelling";

    public const string Failing = "failing";

    public const string Completed = "completed";

    public const string Declined = "declined";

    public const string SoftDeclined = "soft_declined";

    public const string Cancelled = "cancelled";

    public const string Failed = "failed";
}
