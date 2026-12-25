namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Parameter indicating whether this order is related to a new ticket reservation or a modification of an existing one.</summary>
public static class AirlineDataV2TicketChangeIndicator
{
    public const string New = "new";

    public const string Modification = "modification";
}
