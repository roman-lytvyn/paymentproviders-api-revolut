namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The reason this subscription order was created. Value - Description; <c>cycle_billing</c> - The order was automatically generated to collect payment for an ongoing subscription cycle. <c>active_cycle_id</c> is present; <c>settled_cycle_id</c> is present if the previous cycle included usage-based products; <c>final_settlement</c> - The order was automatically generated after the subscription ended to collect outstanding usage-based charges. <c>active_cycle_id</c> is absent; <c>settled_cycle_id</c> is present; <c>setup_intent</c> - The order was manually created by the merchant or customer to update the payment method on file. <c>active_cycle_id</c> is absent; <c>settled_cycle_id</c> is absent;</summary>
public static class SubscriptionOrderBillingReason
{
    public const string CycleBilling = "cycle_billing";

    public const string FinalSettlement = "final_settlement";

    public const string SetupIntent = "setup_intent";
}
