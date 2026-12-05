using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

public class ApplePayDomainsRegisterRequest
{
    /// <summary>Domain name of your website without the scheme (i.e. without <c>http://</c> or <c>https://</c>).</summary>
    [JsonProperty("domain")]
    public string? Domain { get; set; }
}
