using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class ApplePayDomainsUnregisterRequest
{
    /// <summary>Domain name of your website without the scheme (i.e. without <c>http://</c> or <c>https://</c>).</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }

    /// <summary>A short explanation why you remove the domain.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
