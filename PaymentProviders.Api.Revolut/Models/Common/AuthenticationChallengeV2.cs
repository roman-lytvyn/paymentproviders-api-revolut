using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details about the authentication challenge that should be performed to complete the authentication process. For more information about Revolut's 3DS solution, see: 3D Secure overview. Only returned if the payment's state is <c>authentication_challenge</c>.</summary>
public class AuthenticationChallengeV2
{
    /// <summary>Type of the authentication challenge the payment triggers.</summary>
    /// <seealso cref="AuthenticationChallengeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The URL of the authentication challenge.</summary>
    [JsonProperty("acs_url")]
    public string? AcsUrl { get; set; }

    /// <summary>HTML string for the 3DS fingerprint challenge. Revolut automatically moves the payment to the full 3DS challenge if the fingerprint is not handled within 15 seconds.</summary>
    [JsonProperty("fingerprint_html")]
    public string? FingerprintHtml { get; set; }
}
