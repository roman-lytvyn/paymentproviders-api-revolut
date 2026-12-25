namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of the subscription. State - Description; <c>pending</c> - The subscription has been created but is not yet active. This typically occurs when awaiting the first payment or setup completion; <c>active</c> - The subscription is currently active and billing cycles are processing normally; <c>overdue</c> - The subscription has a failed payment and is awaiting resolution; <c>paused</c> - The subscription has been temporarily paused and no billing will occur; <c>cancelled</c> - The subscription has been cancelled and will not renew; <c>finished</c> - The subscription has completed all billing cycles (for limited-duration subscriptions);</summary>
public static class SubscriptionState
{
    public const string Pending = "pending";

    public const string Active = "active";

    public const string Overdue = "overdue";

    public const string Paused = "paused";

    public const string Cancelled = "cancelled";

    public const string Finished = "finished";
}
