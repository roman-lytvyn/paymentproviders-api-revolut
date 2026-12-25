using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class ReportRunsService
{
    private readonly RevolutTransport _transport;

    internal ReportRunsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Create a report run. Start generating a report of all transactions that match the filter and options specified in the request body. Use the returned <c>report_run_id</c> and the Retrieve report run details operation to check the status of the generation. After generation is done, use the Download report file operation to retrieve the CSV. The <c>file_url</c> in the completed report run object is the request URL for that endpoint and requires the same authorisation as any other Merchant API request. Report types The table below helps to choose the right report type for your use case: Report type - What it covers; <c>custom_report</c> - Settled and processing transactions with configurable columns; <c>settlement_report</c> - All settled transactions, with a configurable set of columns; <c>payments_report</c> - All payments including failed and declined ones; <c>payout_statement_report</c> - All transactions contributing to a specific payout; <c>icpp_fee_breakdown_report</c> - IC++ fees per transaction for a specific IC++ charge; IDs across report types Each report type uses a different primary ID, depending on which system the data comes from: ID column - System - Report types; <c>payment_id</c>, <c>id</c> - Acquiring system - identifies a payment attempt - <c>payments_report</c>, <c>icpp_fee_breakdown_report</c>; <c>transaction_id</c> - Core ledger - identifies the settlement entry created when a payment is captured - <c>settlement_report</c>, <c>payout_statement_report</c>, <c>custom_report</c>; <c>order_id</c> - Both systems - bridges the acquiring and ledger perspectives - <c>settlement_report</c>, <c>payments_report</c>, <c>payout_statement_report</c>, <c>custom_report</c>;</summary>
    public Task<RevolutResponse<ReportRun>> CreateAsync(ReportRunsCreateRequest? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportRunsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a report run. Retrieve details of a report run, based on the <c>report_run_id</c>. Use this method to check the status of a report run. If a report run's <c>status</c> is <c>completed</c>, the report file can be downloaded using the <c>file_url</c> for 24 hours after report generation finishes. Once that 24-hour window elapses, the report run remains retrievable but transitions to <c>expired</c>, and the file can no longer be downloaded.</summary>
    public Task<RevolutResponse<ReportRun>> GetAsync(string reportRunId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportRunsApi.Get(reportRunId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Download report file. Use this endpoint to download the generated report file. A generated report file is available for 24 hours after report generation finishes. After that, the report run becomes <c>expired</c> and the file can no longer be downloaded. The response is a raw <c>text/csv</c> file. The first row contains the column headers. The columns included depend on the report type used when creating the report run, and the <c>options.columns</c> list if specified. IDs across report types Revolut uses two separate ID systems across report types: ID column - System - Report types; <c>payment_id</c>, <c>id</c> - Acquiring system - identifies a payment attempt - <c>payments_report</c>, <c>icpp_fee_breakdown_report</c>; <c>transaction_id</c> - Core ledger - identifies the settlement entry created when a payment is captured - <c>settlement_report</c>, <c>payout_statement_report</c>, <c>custom_report</c>; <c>order_id</c> - Both systems - bridges the acquiring and ledger perspectives - <c>settlement_report</c>, <c>payments_report</c>, <c>payout_statement_report</c>, <c>custom_report</c>; A payment and its resulting ledger transaction represent the same event but have different UUIDs. To reconcile <c>payments_report</c> data against <c>settlement_report</c> data, join on <c>order_id</c>. Use the schema selector below to see the available columns for each report type.</summary>
    public Task<RevolutResponse<byte[]>> DownloadFileAsync(string reportRunId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.ReportRunsApi.DownloadFile(reportRunId, _transport.Headers(requestOptions), cancellationToken));
}
