namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Type of the payment method used for the original payment. Available values: Payment method <c>type</c> - Description; <c>apple_pay</c> - The customer paid the order using Apple Pay; <c>apple_tap_to_pay</c> - The customer paid the order using Apple Tap to Pay; <c>card</c> - The customer paid the order using their credit or debit card; <c>google_pay</c> - The customer paid the order using Google Pay; <c>revolut_pay_card</c> - The customer paid the order via Revolut Pay using their credit or debit card; <c>revolut_pay_account</c> - The customer paid the order via Revolut Pay using their Revolut account; <c>sepa_direct_debit</c> - The customer paid the order via SEPA Direct Debit;</summary>
public static class DisputePaymentMethodType
{
    public const string ApplePay = "apple_pay";

    public const string AppleTapToPay = "apple_tap_to_pay";

    public const string Card = "card";

    public const string GooglePay = "google_pay";

    public const string RevolutPayAccount = "revolut_pay_account";

    public const string RevolutPayCard = "revolut_pay_card";

    public const string SepaDirectDebit = "sepa_direct_debit";
}
