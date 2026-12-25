using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class WebhooksRotateSigningSecretRequest
{
    /// <summary>The expiration period of the signing secret in the ISO 8601 format. If defined, when the signing secret is rotated, it continues to be valid until the expiration period passes. Otherwise, it is invalidated immediately. Maximum expiration period is 7 days.</summary>
    [JsonProperty("expiration_period")]
    public string? ExpirationPeriod { get; set; }
}
