namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The result of 3D Secure check. Parameter value - Description; <c>verified</c> - 3D Secure authentication completed successfully; <c>failed</c> - 3D Secure authentication failed; <c>challenge</c> - A 3D Secure challenge is required to complete the authentication; <c>declined</c> - 3D Secure authentication was declined by the issuer;</summary>
public static class CardChecksV2ThreeDsState
{
    public const string Verified = "verified";

    public const string Failed = "failed";

    public const string Challenge = "challenge";

    public const string Declined = "declined";
}
