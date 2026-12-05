using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details about the shipping related to the order, including address, contact information, and individual shipments. Required for merchants shipping physical goods. Omitting this information may trigger additional scrutiny and risk mitigation actions by Revolut.</summary>
public class Shipping
{
    /// <summary>Details of a physical address.</summary>
    [JsonProperty("address")]
    public AddressV3? Address { get; set; }

    /// <summary>Contact details for someone responsible for the shipment. At least <c>email</c> or <c>phone</c> is required.</summary>
    [JsonProperty("contact")]
    public Contact? Contact { get; set; }

    /// <summary>List of individual shipment details.</summary>
    [JsonProperty("shipments")]
    public List<Shipment>? Shipments { get; set; }
}
