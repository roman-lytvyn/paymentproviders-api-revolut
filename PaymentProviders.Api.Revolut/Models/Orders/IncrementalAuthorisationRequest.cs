using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for incrementing an existing payment authorisation with additional amount, reference, or line items.</summary>
public class IncrementalAuthorisationRequest
{
    /// <summary>The new total amount to be authorised (in minor units, e.g., cents). This should be the full new amount, not the increment value. For example, if the current authorised amount is <c>500</c> and you want to add 100, pass <c>600</c>. - Must be greater than or equal to the current authorised amount (incrementing with same amount allowed to extend capture deadline for Mastercard) - The sum of all increment amounts cannot exceed 5x the initial authorised amount (e.g., initial amount £100 allows up to £500 in total increments)</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>External reference for this incremental authorisation. Use your internal charge or invoice ID. This reference is returned in webhooks for easy matching to your system.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>An array of line items included in the order. Each line item represents an individual product or service, along with its quantity, price, taxes, and discounts. Required for merchants collecting payment for one or multiple products/services in one transaction. Omitting this information may trigger additional scrutiny and risk mitigation actions by Revolut.</summary>
    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }
}
