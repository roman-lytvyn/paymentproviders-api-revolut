using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Cost for exceeding the distance limit.</summary>
public class CarRentalV2DistanceLimitAdditionalDistanceCost
{
    /// <summary>The amount of the cost in minor currency units. For example, enter <c>7034</c> for €70.34.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
