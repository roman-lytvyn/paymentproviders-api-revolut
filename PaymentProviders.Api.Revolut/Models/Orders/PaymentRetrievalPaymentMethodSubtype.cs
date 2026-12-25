namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Indicates whether the customer used their card or Revolut account via Revolut Pay.</summary>
public static class PaymentRetrievalPaymentMethodSubtype
{
    public const string RevolutAccount = "revolut_account";

    public const string Card = "card";
}
