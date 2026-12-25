namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The current state of the payment intent. State - Description; <c>pending</c> - Payment intent created and sent to terminal, customer has not yet started interacting; <c>processing</c> - Customer is actively interacting with the terminal (e.g., inserting card, entering PIN); <c>completed</c> - Payment authorization is complete, includes a <c>payment_id</c> in the response; <c>cancelled</c> - Payment intent was cancelled (by system or customer); <c>failed</c> - Payment intent failed due to technical issues (timeout, terminal unavailable, network error);</summary>
public static class PaymentIntentState
{
    public const string Pending = "pending";

    public const string Processing = "processing";

    public const string Completed = "completed";

    public const string Cancelled = "cancelled";

    public const string Failed = "failed";
}
