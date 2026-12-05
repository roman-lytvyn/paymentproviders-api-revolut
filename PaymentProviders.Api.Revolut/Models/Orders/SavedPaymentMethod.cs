using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A saved payment method used to pay for an order, including type, ID, initiator, and environment.</summary>
public class SavedPaymentMethod
{
    /// <summary>Object containing information about the saved payment method used to pay for the order.</summary>
    [JsonProperty("saved_payment_method")]
    public SavedPaymentMethodSavedPaymentMethod? SavedPaymentMethodValue { get; set; }
}
