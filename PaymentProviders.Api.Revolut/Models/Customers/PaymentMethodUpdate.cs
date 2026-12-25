using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Fields to update on a saved payment method.</summary>
public class PaymentMethodUpdate
{
    /// <summary>Update the value of <c>saved_for</c> from <c>merchant</c> to <c>customer</c>. Once updated, this payment method can no longer be used for merchant-initiated transactions (MIT). It can only be used when the customer is present on the checkout page. Value - Description; <c>customer</c> - Restrict this payment method to customer-initiated transactions only;</summary>
    [JsonProperty("saved_for")]
    public string? SavedFor { get; set; }
}
