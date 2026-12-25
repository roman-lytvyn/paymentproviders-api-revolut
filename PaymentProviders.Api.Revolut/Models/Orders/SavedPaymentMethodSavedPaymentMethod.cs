using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing information about the saved payment method used to pay for the order.</summary>
public class SavedPaymentMethodSavedPaymentMethod
{
    /// <summary>Type of saved payment method.</summary>
    /// <seealso cref="SavedPaymentMethodSavedPaymentMethodType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Saved payment method ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Indicates who is allowed to initiate the payment.</summary>
    /// <seealso cref="SavedPaymentMethodSavedPaymentMethodInitiator"/>
    [JsonProperty("initiator")]
    public string? Initiator { get; set; }

    /// <summary>Environment object, indicating in which environment the payment was made. Only required if <c>initiator: customer</c>. Only <c>browser</c> is available at the moment.</summary>
    [JsonProperty("environment")]
    public MerchantRevolutEnvironment? Environment { get; set; }
}
