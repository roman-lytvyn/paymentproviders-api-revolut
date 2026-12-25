namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The capture mode of the order. <c>automatic</c> is used by default. Parameter value - Description; <c>automatic</c> - The order is captured automatically after payment authorisation; <c>manual</c> - The order is not captured automatically. You must manually capture the order later; For more information, see Capture an order.</summary>
public static class CaptureModeV2
{
    public const string Automatic = "automatic";

    public const string Manual = "manual";
}
