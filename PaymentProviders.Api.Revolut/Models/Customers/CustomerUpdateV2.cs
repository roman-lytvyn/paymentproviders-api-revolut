using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The request body for updating a customer. All fields are optional. Only the fields provided in the request will be updated. <c>business_name</c> is not supported in this version of the API.</summary>
public class CustomerUpdateV2
{
    /// <summary>The full name of the customer.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The phone number of the customer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The birth date of the customer.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }
}
