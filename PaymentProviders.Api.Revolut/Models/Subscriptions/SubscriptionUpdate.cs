using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for updating a subscription's external reference.</summary>
public class SubscriptionUpdate
{
    /// <summary>Optional external reference for the subscription. Use this field to store your own system's identifier for easy tracking and correlation.</summary>
    [JsonProperty("external_reference")]
    public string? ExternalReference { get; set; }
}
