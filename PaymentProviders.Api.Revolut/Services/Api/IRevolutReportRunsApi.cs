using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutReportRunsApi
{
    [Post("/api/report-runs")]
    Task<ApiResponse<ReportRun>> Create([Body] ReportRunsCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/report-runs/{reportRunId}")]
    Task<ApiResponse<ReportRun>> Get(string reportRunId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/report-runs/{reportRunId}/file")]
    Task<ApiResponse<HttpContent>> DownloadFile(string reportRunId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
