using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The customer to disburse funds to. Use the <c>type</c> field to determine the customer variant. Required when the destination card is saved with <c>save: true</c> or when the destination is a saved payment method.</summary>
public class DisbursementCustomer
{
    /// <summary>The type of the customer.</summary>
    /// <seealso cref="DisbursementCustomerType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The full name of the customer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The phone number of the customer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The birth date of the customer.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }

    /// <summary>Unique identifier for the customer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
