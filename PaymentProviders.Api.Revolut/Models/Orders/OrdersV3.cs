using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A paginated list of orders.</summary>
public class OrdersV3
{
    /// <summary>List of orders.</summary>
    [JsonProperty("orders")]
    public List<OrderSimplifiedV3>? Orders { get; set; }
}
