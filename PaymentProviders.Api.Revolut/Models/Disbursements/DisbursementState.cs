namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The current state of the disbursement. State - Description; <c>pending</c> - The disbursement has been created and is awaiting processing; <c>processing</c> - The disbursement is being processed by Revolut and the card schemes; <c>completed</c> - The disbursement was successfully sent to the destination; <c>declined</c> - The disbursement could not be completed. When present, the <c>reason</c> field explains why;</summary>
public static class DisbursementState
{
    public const string Pending = "pending";

    public const string Processing = "processing";

    public const string Completed = "completed";

    public const string Declined = "declined";
}
