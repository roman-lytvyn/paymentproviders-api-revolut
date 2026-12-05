namespace PaymentProviders.Api.Revolut.Models;

public static class ReportRunsCreateRequestFilterEntityStates
{
    public const string Completed = "completed";

    public const string Processing = "processing";

    public const string Cancelled = "cancelled";

    public const string Reverted = "reverted";

    public const string Failed = "failed";

    public const string Declined = "declined";
}
