namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Indicates in which case this saved payment method can be used for payments. Value - Description; <c>customer</c> - This payment method can be used only when the customer is on the checkout page; <c>merchant</c> - This payment method can be used without the customer being on the checkout page, and the merchant can initiate transactions, for example, to take payments for recurring transactions;</summary>
public static class SavedFor
{
    public const string Customer = "customer";

    public const string Merchant = "merchant";
}
