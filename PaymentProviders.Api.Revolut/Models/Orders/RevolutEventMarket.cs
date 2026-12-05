namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Indicates the relationship between the ticket vendor and the event organiser. Parameter value - Description; <c>primary</c> - The merchant is the organiser and primary distributor of the tickets; <c>secondary</c> - The merchant is a reseller, only distributing the tickets;</summary>
public static class RevolutEventMarket
{
    public const string Primary = "primary";

    public const string Secondary = "secondary";
}
