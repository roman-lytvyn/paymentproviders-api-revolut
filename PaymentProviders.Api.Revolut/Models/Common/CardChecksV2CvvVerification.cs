namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The result of CVV verification. Parameter value - Description; <c>match</c> - CVV matches the card's CVV; <c>not_match</c> - CVV does not match the card's CVV; <c>incorrect</c> - CVV format is incorrect for this type of card; <c>not_processed</c> - CVV verification was not performed;</summary>
public static class CardChecksV2CvvVerification
{
    public const string Match = "match";

    public const string NotMatch = "not_match";

    public const string Incorrect = "incorrect";

    public const string NotProcessed = "not_processed";
}
