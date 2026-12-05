namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of the scheduled action. Value - Description; <c>cancel</c> - A cancellation scheduled to take effect at the end of the current billing cycle; <c>change_plan_variation</c> - A plan variation change scheduled to take effect at the end of the current billing cycle;</summary>
public static class SubscriptionScheduledActionType
{
    public const string Cancel = "cancel";

    public const string ChangePlanVariation = "change_plan_variation";
}
