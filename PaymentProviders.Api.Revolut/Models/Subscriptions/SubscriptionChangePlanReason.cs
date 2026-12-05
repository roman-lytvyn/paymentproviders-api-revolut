namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The reason for the scheduled action. This field is informational and does not affect how the action is processed. Value - Description; <c>customer_request</c> - The action was requested by the customer; <c>merchant_request</c> - The action was initiated by the merchant;</summary>
public static class SubscriptionChangePlanReason
{
    public const string CustomerRequest = "customer_request";

    public const string MerchantRequest = "merchant_request";
}
