using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A lightweight customer object embedded in an order. This is a simplified representation intended for the order context. For the full customer object including all payment methods, use the Retrieve a customer endpoint.</summary>
public class OrderCustomerV2
{
    /// <summary>Unique identifier for the customer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The phone number of the customer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The full name of the customer.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The birth date of the customer.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }
}
