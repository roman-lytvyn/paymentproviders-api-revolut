namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Represents the state of the dispute. It indicates either the final outcome of the dispute or if further action is required. Parameter value - Description; <c>needs_response</c> - Indicates that the dispute requires a response or action from the merchant; <c>under_review</c> - Indicates that the dispute is currently under review, and the outcome is pending; <c>won</c> - Indicates that the dispute has been resolved in favor of the merchant; <c>lost</c> - Indicates that the dispute has been resolved against the merchant;</summary>
public static class DisputeState
{
    public const string NeedsResponse = "needs_response";

    public const string UnderReview = "under_review";

    public const string Won = "won";

    public const string Lost = "lost";
}
