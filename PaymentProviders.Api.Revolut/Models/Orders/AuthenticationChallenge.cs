using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details about the authentication challenge that should be performed to complete the authentication process. For more information about Revolut's 3DS solution, see: 3D Secure overview. Only returned if the payment's state is <c>authentication_challenge</c>.</summary>
public class AuthenticationChallenge
{
    /// <summary>Type of the authentication challenge the payment triggers.</summary>
    /// <seealso cref="AuthenticationChallengeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The URL of the authentication challenge.</summary>
    [JsonProperty("acs_url")]
    public string? AcsUrl { get; set; }

    /// <summary>The URL of the fingerprint. (Used only internally by Revolut.)</summary>
    [JsonProperty("fingerprint_url")]
    public string? FingerprintUrl { get; set; }

    /// <summary>Data about the fingerprint used for authentication. (Used only internally by Revolut.)</summary>
    [JsonProperty("fingerprint_data")]
    public string? FingerprintData { get; set; }
}
