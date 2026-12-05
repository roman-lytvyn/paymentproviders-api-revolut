namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The state of the order in its lifecycle. State - Description; <c>pending</c> - Order created, awaiting payment; <c>processing</c> - Payment is being processed; <c>authorised</c> - Payment authorised but not yet captured (for manual capture); <c>completed</c> - Payment successfully captured and settled; <c>cancelled</c> - Order was cancelled; <c>failed</c> - Payment failed; For more information, see: Order and payment lifecycle</summary>
public static class OrderState
{
    public const string Pending = "pending";

    public const string Processing = "processing";

    public const string Authorised = "authorised";

    public const string Completed = "completed";

    public const string Cancelled = "cancelled";

    public const string Failed = "failed";
}
