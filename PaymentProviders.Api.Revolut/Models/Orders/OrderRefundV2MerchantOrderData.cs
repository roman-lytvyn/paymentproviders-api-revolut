using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object for providing additional information stored in the merchant's order management system.</summary>
public class OrderRefundV2MerchantOrderData
{
    /// <summary>Merchant order ID for external reference. Use this field to set the ID that your own system can use to easily track orders.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }
}
