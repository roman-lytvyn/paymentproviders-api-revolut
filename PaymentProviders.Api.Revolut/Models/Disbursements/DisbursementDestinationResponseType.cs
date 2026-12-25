namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of the destination the disbursement was sent to. Destination type - Description; <c>apple_pay</c> - The disbursement was sent to an Apple Pay Device Primary Account Number (DPAN); <c>card</c> - The disbursement was sent to a card; <c>google_pay</c> - The disbursement was sent to a Google Pay Device Primary Account Number (DPAN) or FPAN (Funding Primary Account Number); <c>revolut_pay</c> - The disbursement was sent to the customer's Revolut Pay account;</summary>
public static class DisbursementDestinationResponseType
{
    public const string ApplePay = "apple_pay";

    public const string Card = "card";

    public const string GooglePay = "google_pay";

    public const string RevolutPay = "revolut_pay";
}
