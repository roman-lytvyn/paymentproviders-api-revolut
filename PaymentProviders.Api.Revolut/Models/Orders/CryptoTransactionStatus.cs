namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The status of the crypto transaction.</summary>
public static class CryptoTransactionStatus
{
    public const string Pending = "pending";

    public const string Failed = "failed";

    public const string Cancelled = "cancelled";

    public const string Completed = "completed";
}
