using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Represents a single incremental authorisation attempt on an order. The <c>incremental_authorisations</c> array tracks all increment attempts (successful and failed) in chronological order.</summary>
public class IncrementalAuthorisation
{
    /// <summary>The new total amount requested in this increment (in minor units).</summary>
    [JsonProperty("new_amount")]
    public long? NewAmount { get; set; }

    /// <summary>The previously authorised amount before this increment (in minor units).</summary>
    [JsonProperty("old_amount")]
    public long? OldAmount { get; set; }

    /// <summary>The state of this incremental authorization attempt. State - Description; <c>pending</c> - Increment registered in system, not yet submitted to card network; <c>processing</c> - Increment is being processed by card network; <c>authorised</c> - Increment was successfully authorised; <c>declined</c> - Increment was declined by card issuer; <c>failed</c> - Increment failed due to technical error (not an issuer decline);</summary>
    /// <seealso cref="IncrementalAuthorisationState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>External reference for this incremental authorisation. Use your internal charge or invoice ID. This reference is returned in webhooks for easy matching to your system.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>Line items associated with this increment (if provided). If the increment is successful, these line items will override the existing order line items.</summary>
    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }

    /// <summary>Reason why increment was declined or failed. Only present when <c>state</c> is <c>declined</c> or <c>failed</c>.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
