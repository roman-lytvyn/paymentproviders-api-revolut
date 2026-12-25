namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of authorisation for the order. Used with manual capture mode. If omitted, <c>final</c> is used by default. Pre-authorisation Pre-authorisation allows you to reserve funds on a customer's card without immediately capturing them. This is useful for scenarios like: - Hotel bookings where the final amount may vary - Car rentals where additional charges may apply - Deposits that need to be held temporarily Parameter value - Description; <c>final</c> - Standard authorisation for immediate or near-immediate capture; <c>pre_authorisation</c> - Reserve funds for later capture, used with manual capture mode; Pre-authorisation must be used with <c>capture_mode: manual</c>. For more information, see Capture an order.</summary>
public static class AuthorisationType
{
    public const string Final = "final";

    public const string PreAuthorisation = "pre_authorisation";
}
