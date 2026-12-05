using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class ReportRunsCreateRequest
{
    /// <summary>Filtering parameters to be applied to the report. For <c>settlement_report</c> and <c>custom_report</c>, <c>from</c> and <c>to</c> are evaluated against the transaction <c>created_date</c>, not the original payment-start timeframe or the <c>payment_created_date</c> and <c>payment_captured_date</c> columns.</summary>
    [JsonProperty("filter")]
    public ReportRunFilter? Filter { get; set; }

    /// <summary>Format of the generated report file.</summary>
    [JsonProperty("format")]
    public string? Format { get; set; }

    /// <summary>Type of the report. Report type - Description; <c>settlement_report</c> - All settled transactions associated with a Merchant account, with a configurable set of columns; <c>custom_report</c> - Settled and processing transactions associated with a Merchant account, with a configurable set of columns; <c>payments_report</c> - Payments report provides details of all payments associated with a Merchant account, including failed and declined payments. Supports filtering by <c>from</c> and <c>to</c> creation timestamps, and optionally by <c>entity_states</c>; <c>payout_statement_report</c> - Payout statement Reports provide a detailed breakdown of all transactions contributing to a specific payout amount. It requires the additional parameter <c>filter.payout_id</c>, which should be obtained from the payout ID retrieved via the payout list endpoint or from webhook events; <c>icpp_fee_breakdown_report</c> - IC++ fee breakdown reports provide a detailed breakdown of fees for each IC++ transaction related to a payout. It requires the additional parameter <c>filter.icpp_charge_id</c>, which should be obtained from the <c>related_icpp_charge_id</c> column in the Payout statement report. A separate report should be generated for each IC++ transaction;</summary>
    /// <seealso cref="ReportRunType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Further options to customise the report.</summary>
    [JsonProperty("options")]
    public ReportRunSettlementOptions? Options { get; set; }
}
