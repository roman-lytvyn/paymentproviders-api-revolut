namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The reason for challenging the dispute.</summary>
public static class DisputeChallengeReason
{
    public const string ProductAlreadyDelivered = "product_already_delivered";

    public const string RefundAlreadyIssued = "refund_already_issued";

    public const string DisagreeWithCustomersClaim = "disagree_with_customers_claim";
}
