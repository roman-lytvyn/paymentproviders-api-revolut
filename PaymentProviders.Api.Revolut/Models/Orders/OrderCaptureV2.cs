using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Order capture request parameters. You can optionally provide line items when capturing an order. This is useful when you need to adjust the final order details at capture time (for example, when doing partial captures with specific items, or when the final delivered items differ from the initial authorisation). If you provide <c>line_items</c> when capturing, they will overwrite the original line items that were provided during order creation or update. Make sure to include all the items you want to be associated with the captured order.</summary>
public class OrderCaptureV2
{
    /// <summary>Specify an amount to capture, in minor currency units. The amount must not exceed the authorised amount. An order can only be captured once. Partial capture is supported by sending an amount lower than the authorised amount. The uncaptured amount will be voided. If you resend a capture request for an order that is already captured, no additional capture is performed. Resending with the same amount returns the current order state, while resending with a different amount returns an error. If not provided, it defaults to the authorised amount (full capture will be executed).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>An array of line items included in the order. Each line item represents an individual product or service, along with its quantity, price, taxes, and discounts. Required for merchants collecting payment for one or multiple products/services in one transaction. Omitting this information may trigger additional scrutiny and risk mitigation actions by Revolut.</summary>
    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }
}
