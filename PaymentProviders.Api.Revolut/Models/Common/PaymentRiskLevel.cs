namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The risk level of the card. If the risk level is <c>high</c>, the payment might be declined.</summary>
public static class PaymentRiskLevel
{
    public const string Low = "low";

    public const string High = "high";
}
