using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A list of configured webhooks for the merchant.</summary>
public class RevolutWebhooks
{
    /// <summary>List of webhooks.</summary>
    [JsonProperty("webhooks")]
    public List<WebhookV2>? Webhooks { get; set; }
}
