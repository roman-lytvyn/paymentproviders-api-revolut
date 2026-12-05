using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The person who made the payment. This object is present when an email or phone number is provided during the payment flow. Capturing payer details lets you identify exactly who authorised the charge, reach the right person for receipts or refund queries, and support compliance or fraud-review workflows where the paying identity matters.</summary>
public class Payer
{
    /// <summary>The email of the person who made the payment.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The phone number of the payer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
