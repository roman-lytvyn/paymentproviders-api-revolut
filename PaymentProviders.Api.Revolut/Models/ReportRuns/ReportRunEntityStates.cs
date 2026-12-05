namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Select transactions by state to be included in the report. Value - Description; <c>completed</c> - Include transactions that reached their final successful state; <c>processing</c> - Include transactions that are still being processed; <c>cancelled</c> - Include transactions that were cancelled before final completion; <c>reverted</c> - Include transactions that were reversed after initial creation; If not provided, only <c>completed</c> transactions will be included in the report.</summary>
public static class ReportRunEntityStates
{
    public const string Completed = "completed";

    public const string Processing = "processing";

    public const string Cancelled = "cancelled";

    public const string Reverted = "reverted";
}
