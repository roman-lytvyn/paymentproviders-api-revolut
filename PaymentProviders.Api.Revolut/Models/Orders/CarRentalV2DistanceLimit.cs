using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing distance limit information.</summary>
public class CarRentalV2DistanceLimit
{
    /// <summary>The maximum distance allowed.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>The unit of distance.</summary>
    /// <seealso cref="CarRentalV2DistanceLimitUnit"/>
    [JsonProperty("unit")]
    public string? Unit { get; set; }

    /// <summary>Cost for exceeding the distance limit.</summary>
    [JsonProperty("additional_distance_cost")]
    public CarRentalV2DistanceLimitAdditionalDistanceCost? AdditionalDistanceCost { get; set; }
}
