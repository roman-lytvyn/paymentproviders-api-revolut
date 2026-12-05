namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of the subscription plan. State - Description; <c>active</c> - The plan is active and can be used to create new subscriptions; <c>deactivated</c> - The plan has been deactivated and cannot be used for new subscriptions;</summary>
public static class SubscriptionPlanState
{
    public const string Active = "active";

    public const string Deactivated = "deactivated";
}
