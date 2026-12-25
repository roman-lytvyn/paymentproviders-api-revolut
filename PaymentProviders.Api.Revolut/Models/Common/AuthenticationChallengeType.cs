namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Type of the authentication challenge the payment triggers.</summary>
public static class AuthenticationChallengeType
{
    public const string ThreeDs = "three_ds";

    public const string ThreeDsFingerprint = "three_ds_fingerprint";
}
