using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The details of the 3D Secure check. Only for orders with successful payments. Not returned for Apple Pay and Google Pay payments.</summary>
public class CardChecksV2ThreeDs
{
    /// <summary>The Electronic Commerce Indicator (ECI) value corresponds to the authentication result and indicates the level of security used when the payment information was provided.</summary>
    [JsonProperty("eci")]
    public string? Eci { get; set; }

    /// <summary>The result of 3D Secure check. Parameter value - Description; <c>verified</c> - 3D Secure authentication completed successfully; <c>failed</c> - 3D Secure authentication failed; <c>challenge</c> - A 3D Secure challenge is required to complete the authentication; <c>declined</c> - 3D Secure authentication was declined by the issuer;</summary>
    /// <seealso cref="CardChecksV2ThreeDsState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The 3D Secure version.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }
}
