namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of the order.</summary>
public static class OrderTypeV2
{
    public const string Payment = "payment";

    public const string PaymentRequest = "payment_request";

    public const string Refund = "refund";

    public const string Chargeback = "chargeback";

    public const string ChargebackReversal = "chargeback_reversal";

    public const string CreditReimbursement = "credit_reimbursement";
}
