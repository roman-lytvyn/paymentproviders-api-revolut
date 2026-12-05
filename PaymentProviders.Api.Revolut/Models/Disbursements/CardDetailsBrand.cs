namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The brand of the card. Returned for Visa and Mastercard cards only. Omitted from the response for other card schemes.</summary>
public static class CardDetailsBrand
{
    public const string Visa = "visa";

    public const string Mastercard = "mastercard";
}
