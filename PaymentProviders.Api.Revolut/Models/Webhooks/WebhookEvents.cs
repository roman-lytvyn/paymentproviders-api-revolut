namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The available event types your can listen to.</summary>
public static class WebhookEvents
{
    public const string OrderCompleted = "ORDER_COMPLETED";

    public const string OrderAuthorised = "ORDER_AUTHORISED";

    public const string OrderCancelled = "ORDER_CANCELLED";

    public const string OrderFailed = "ORDER_FAILED";

    public const string OrderIncrementalAuthorisationAuthorised = "ORDER_INCREMENTAL_AUTHORISATION_AUTHORISED";

    public const string OrderIncrementalAuthorisationDeclined = "ORDER_INCREMENTAL_AUTHORISATION_DECLINED";

    public const string OrderIncrementalAuthorisationFailed = "ORDER_INCREMENTAL_AUTHORISATION_FAILED";

    public const string OrderPaymentAuthenticationChallenged = "ORDER_PAYMENT_AUTHENTICATION_CHALLENGED";

    public const string OrderPaymentAuthenticated = "ORDER_PAYMENT_AUTHENTICATED";

    public const string OrderPaymentAuthorisationStarted = "ORDER_PAYMENT_AUTHORISATION_STARTED";

    public const string OrderPaymentDeclined = "ORDER_PAYMENT_DECLINED";

    public const string OrderPaymentFailed = "ORDER_PAYMENT_FAILED";

    public const string SubscriptionInitiated = "SUBSCRIPTION_INITIATED";

    public const string SubscriptionFinished = "SUBSCRIPTION_FINISHED";

    public const string SubscriptionCancelled = "SUBSCRIPTION_CANCELLED";

    public const string SubscriptionOverdue = "SUBSCRIPTION_OVERDUE";

    public const string PayoutInitiated = "PAYOUT_INITIATED";

    public const string PayoutCompleted = "PAYOUT_COMPLETED";

    public const string PayoutFailed = "PAYOUT_FAILED";

    public const string DisputeActionRequired = "DISPUTE_ACTION_REQUIRED";

    public const string DisputeUnderReview = "DISPUTE_UNDER_REVIEW";

    public const string DisputeWon = "DISPUTE_WON";

    public const string DisputeLost = "DISPUTE_LOST";

    public const string DisbursementCompleted = "DISBURSEMENT_COMPLETED";

    public const string DisbursementDeclined = "DISBURSEMENT_DECLINED";

    public const string DisbursementRefundCompleted = "DISBURSEMENT_REFUND_COMPLETED";
}
