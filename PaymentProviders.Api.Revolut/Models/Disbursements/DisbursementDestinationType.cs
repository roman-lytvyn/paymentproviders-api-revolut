namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of the disbursement destination.</summary>
public static class DisbursementDestinationType
{
    public const string ApplePay = "apple_pay";

    public const string Card = "card";

    public const string GooglePay = "google_pay";

    public const string SavedPaymentMethod = "saved_payment_method";
}
