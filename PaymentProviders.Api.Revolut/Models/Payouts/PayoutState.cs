namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of the payout.</summary>
public static class PayoutState
{
    public const string Processing = "processing";

    public const string Completed = "completed";

    public const string Failed = "failed";
}
