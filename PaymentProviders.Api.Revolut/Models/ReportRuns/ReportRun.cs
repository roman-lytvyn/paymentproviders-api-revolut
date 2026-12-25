using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The <c>ReportRunDetails</c> object contains all information associated with a specific report run, identified by the <c>report_run_id</c>.</summary>
public class ReportRun
{
    /// <summary>Unique ID used for accessing report details. Use this to check report generation status.</summary>
    [JsonProperty("report_run_id")]
    public string? ReportRunId { get; set; }

    /// <summary>Current status of the report run. Value - Description; <c>processing</c> - Report generation is still in progress; <c>completed</c> - Report generation finished successfully and the file is available to download for 24 hours via <c>file_url</c>; <c>failed</c> - Report generation failed and no report file is available; <c>expired</c> - Report generation previously completed, but the 24-hour file availability window has elapsed and the file can no longer be downloaded;</summary>
    /// <seealso cref="ReportRunStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Use this link to download the report file. Available only when <c>status</c> is <c>completed</c>, and only for 24 hours after report generation finishes.</summary>
    [JsonProperty("file_url")]
    public string? FileUrl { get; set; }
}
