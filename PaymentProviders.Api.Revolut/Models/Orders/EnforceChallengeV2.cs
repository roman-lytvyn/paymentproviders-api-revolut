namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The enforce challenge mode. <c>automatic</c> is used by default. Parameter value - Description; <c>automatic</c> - The payments created for an order will have challenge requirement calculated by our fraud mechanisms. Not all payments will trigger a 3DS challenge; <c>forced</c> - The payments created for an order will always require a 3DS challenge. Currently only supported for card payments;</summary>
public static class EnforceChallengeV2
{
    public const string Automatic = "automatic";

    public const string Forced = "forced";
}
