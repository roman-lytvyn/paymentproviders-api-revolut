using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Subscription details linked to the order. Use this object to match an order with its underlying subscription and understand the billing context in which the order was created. Only present on orders created by a subscription.</summary>
public class SubscriptionData
{
    /// <summary>Unique identifier for the subscription.</summary>
    [JsonProperty("subscription_id")]
    public string? SubscriptionId { get; set; }

    /// <summary>The unique identifier of the active (pre-paid) subscription cycle that this order collects payment for. This is the current billing cycle whose recurring charges are being collected in advance by this order. For example, if a subscription cycle covers 1-31 July and the order is generated on 1 July, this field identifies that July cycle.</summary>
    [JsonProperty("active_cycle_id")]
    public string? ActiveCycleId { get; set; }

    /// <summary>The unique identifier of the settled (post-paid) subscription cycle whose usage-based charges this order collects. This is the previous billing cycle whose usage is being settled by this order. For example, if a subscription cycle covers usage from 1-30 June and the order is generated on 10 July, this field identifies that June cycle.</summary>
    [JsonProperty("settled_cycle_id")]
    public string? SettledCycleId { get; set; }

    /// <summary>The reason this subscription order was created. Value - Description; <c>cycle_billing</c> - The order was automatically generated to collect payment for an ongoing subscription cycle. <c>active_cycle_id</c> is present; <c>settled_cycle_id</c> is present if the previous cycle included usage-based products; <c>final_settlement</c> - The order was automatically generated after the subscription ended to collect outstanding usage-based charges. <c>active_cycle_id</c> is absent; <c>settled_cycle_id</c> is present; <c>setup_intent</c> - The order was manually created by the merchant or customer to update the payment method on file. <c>active_cycle_id</c> is absent; <c>settled_cycle_id</c> is absent;</summary>
    /// <seealso cref="SubscriptionOrderBillingReason"/>
    [JsonProperty("billing_reason")]
    public string? BillingReason { get; set; }
}
