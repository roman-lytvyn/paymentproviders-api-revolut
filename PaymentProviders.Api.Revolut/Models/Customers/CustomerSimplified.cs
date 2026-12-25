using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A customer object.</summary>
public class CustomerSimplified
{
    /// <summary>Unique identifier for the customer.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The full name of the customer.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The email address of the customer.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The phone number of the customer in E.164 format.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }

    /// <summary>The date and time the customer was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the customer was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
