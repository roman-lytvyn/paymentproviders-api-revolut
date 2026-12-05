namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The result of cardholder verification.</summary>
public static class CardChecksV2Cardholder
{
    public const string Match = "match";

    public const string NotMatch = "not_match";

    public const string NA = "n_a";

    public const string Invalid = "invalid";
}
