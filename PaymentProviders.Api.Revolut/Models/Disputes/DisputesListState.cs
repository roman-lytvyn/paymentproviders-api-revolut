namespace PaymentProviders.Api.Revolut.Models;

public static class DisputesListState
{
    public const string NeedsResponse = "needs_response";

    public const string UnderReview = "under_review";

    public const string Won = "won";

    public const string Lost = "lost";
}
