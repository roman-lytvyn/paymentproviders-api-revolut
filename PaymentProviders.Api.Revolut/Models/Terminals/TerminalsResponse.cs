using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Response containing a list of terminals.</summary>
public class TerminalsResponse
{
    /// <summary>List of terminal devices.</summary>
    [JsonProperty("terminals")]
    public List<Terminal>? Terminals { get; set; }
}
