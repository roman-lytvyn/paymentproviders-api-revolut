namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of the ticket. Parameter value - Description; <c>fixed</c> - Non-modifiable once confirmed; <c>flexible</c> - Allows modifications or cancellations under specified conditions;</summary>
public static class AirlineDataV2TicketType
{
    public const string Fixed = "fixed";

    public const string Flexible = "flexible";
}
