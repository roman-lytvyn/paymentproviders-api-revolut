namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The type of payment method used for the subscription. Type - Description; <c>automatic</c> - Payments are automatically charged to the customer's saved payment method; <c>manual</c> - Payments require manual processing by the customer;</summary>
public static class SubscriptionPaymentMethodType
{
    public const string Automatic = "automatic";

    public const string Manual = "manual";
}
