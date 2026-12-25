namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of card funding.</summary>
public static class PaymentMethodV2Funding
{
    public const string Credit = "credit";

    public const string Debit = "debit";

    public const string Prepaid = "prepaid";
}
