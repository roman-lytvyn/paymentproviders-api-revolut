using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Contact details for someone responsible for the shipment. At least <c>email</c> or <c>phone</c> is required.</summary>
public class Contact
{
    /// <summary>Full name of the contact person.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Email address of the contact person.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Phone number of the contact person.</summary>
    [JsonProperty("phone")]
    public string? Phone { get; set; }
}
