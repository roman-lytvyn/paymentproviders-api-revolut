namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of the subscription cycle. State - Description; <c>pending</c> - The cycle has been created but has not yet started. A cycle can enter this state automatically when usage is reported for a future cycle via <c>POST /api/subscription-usages</c>; <c>active</c> - The cycle is currently active and in progress; <c>finished</c> - The cycle has completed;</summary>
public static class SubscriptionCycleState
{
    public const string Pending = "pending";

    public const string Active = "active";

    public const string Finished = "finished";
}
