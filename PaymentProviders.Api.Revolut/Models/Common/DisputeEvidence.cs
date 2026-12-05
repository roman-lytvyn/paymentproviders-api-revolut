using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The ID of an uploaded piece of dispute evidence.</summary>
public class DisputeEvidence
{
    /// <summary>The ID of the uploaded evidence.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
