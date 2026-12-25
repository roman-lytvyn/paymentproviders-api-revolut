namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Indicates whether the booking terms are fixed or flexible. Parameter value - Description; <c>fixed</c> - Non-modifiable once confirmed; <c>flexible</c> - Allows modifications or cancellations under specified conditions;</summary>
public static class LodgingBookingType
{
    public const string Fixed = "fixed";

    public const string Flexible = "flexible";
}
