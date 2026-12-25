namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Parameter indicating whether the booking is refundable, partially refundable, or not refundable.</summary>
public static class Refundability
{
    public const string Refundable = "refundable";

    public const string NonRefundable = "non_refundable";

    public const string PartiallyRefundable = "partially_refundable";
}
