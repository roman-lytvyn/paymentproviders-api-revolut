namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Current status of the report run. Value - Description; <c>processing</c> - Report generation is still in progress; <c>completed</c> - Report generation finished successfully and the file is available to download for 24 hours via <c>file_url</c>; <c>failed</c> - Report generation failed and no report file is available; <c>expired</c> - Report generation previously completed, but the 24-hour file availability window has elapsed and the file can no longer be downloaded;</summary>
public static class ReportRunStatus
{
    public const string Processing = "processing";

    public const string Completed = "completed";

    public const string Failed = "failed";

    public const string Expired = "expired";
}
