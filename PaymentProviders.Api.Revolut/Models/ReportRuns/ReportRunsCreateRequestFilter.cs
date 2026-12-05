using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class ReportRunsCreateRequestFilter
{
    /// <summary>This parameter specifies the start boundary for filtering report data. It accepts ETC/UTC date and time in ISO 8601 format and includes all matching records on or after this timestamp. Combined with the <c>to</c> parameter, this determines the report's timeframe, including all matching records between the two values. For example, by setting the <c>from</c> parameter to <c>2021-01-01T00:00:00Z</c>, the report will include matching records from the first second of January 1, 2021, UTC, and onwards.</summary>
    [JsonProperty("from")]
    public string? From { get; set; }

    /// <summary>This parameter specifies the end boundary for filtering report data. It accepts ETC/UTC date and time in ISO 8601 format and includes all matching records before this timestamp (exclusive). Combined with the <c>from</c> parameter, this determines the timeframe for the report, including all matching records between the two values. For example, setting the <c>to</c> parameter to <c>2021-12-31T23:59:59Z</c> will include all matching records in the report up to, but not including, the last second of December 31, 2021, UTC.</summary>
    [JsonProperty("to")]
    public string? To { get; set; }

    /// <summary>Select source entity families to be included in the report. Value - Description; <c>payment</c> - Include rows originating from payment settlement activity; <c>refund</c> - Include rows originating from refund activity; <c>dispute</c> - Include rows originating from dispute and chargeback activity; These values are filter input categories. They do not map 1:1 to the CSV <c>type</c> output column. For example, a settlement report filtered with <c>payment</c>, <c>refund</c>, and <c>dispute</c> can still return CSV <c>type</c> values such as <c>SETTLEMENT</c>, <c>REFUND</c>, <c>CHARGEBACK</c>, and <c>CHARGEBACK_REVERSAL</c>.</summary>
    /// <seealso cref="ReportRunEntityTypes"/>
    [JsonProperty("entity_types")]
    public List<string>? EntityTypes { get; set; }

    /// <seealso cref="ReportRunsCreateRequestFilterEntityStates"/>
    [JsonProperty("entity_states")]
    public List<string>? EntityStates { get; set; }

    /// <summary>Select transactions with specific currencies to include in the report. Provide ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Select transactions by location ID to be included in the report. For more information, see: Locations.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Permanent payout ID used for payouts operations.</summary>
    [JsonProperty("payout_id")]
    public string? PayoutId { get; set; }

    /// <summary>Permanent ID of of the IC++ fee related to a payout transaction. This ID can be obtained from the <c>related_icpp_charge_id</c> column of a payout statement report.</summary>
    [JsonProperty("icpp_charge_id")]
    public string? IcppChargeId { get; set; }
}
