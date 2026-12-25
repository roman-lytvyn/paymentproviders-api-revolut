using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A refund of a disbursement, initiated by the card scheme and returned to your merchant account.</summary>
public class DisbursementRefund
{
    /// <summary>Permanent disbursement refund ID used for disbursement refund operations.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The time the refund was received.</summary>
    [JsonProperty("received_at")]
    public string? ReceivedAt { get; set; }

    /// <summary>The amount of the refund in minor currency units.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The ID of the refunded disbursement.</summary>
    [JsonProperty("disbursement_id")]
    public string? DisbursementId { get; set; }
}
