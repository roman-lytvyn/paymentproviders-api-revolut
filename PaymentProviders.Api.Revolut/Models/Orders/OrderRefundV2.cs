using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The request body for creating a refund order.</summary>
public class OrderRefundV2
{
    /// <summary>The amount to be refunded, specified in the smallest currency unit (e.g., cents for USD, pence for GBP).</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. Must match the <c>currency</c> of the original order to be refunded. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Object for providing additional information stored in the merchant's order management system.</summary>
    [JsonProperty("merchant_order_data")]
    public OrderRefundV2MerchantOrderData? MerchantOrderData { get; set; }

    /// <summary>Additional information to track your orders in your system, by providing custom metadata using <c>"" : ""</c> pairs. Restrictions: - Both keys and values must be <c>string</c>s - Values cannot be <c>null</c>. - Max number of key-value pairs: <c>50</c> - Max length of values: <c>500</c> characters - Format of keys: Must start with a letter and contain only letters, digits, and underscores. Max 40 characters. Pattern: <c>^[a-zA-Z][a-zA-Z\\d_]{0,39}$</c></summary>
    [JsonProperty("metadata")]
    public Dictionary<string, object>? Metadata { get; set; }

    /// <summary>An optional, user-facing description for the refund. This may be displayed to the customer.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
