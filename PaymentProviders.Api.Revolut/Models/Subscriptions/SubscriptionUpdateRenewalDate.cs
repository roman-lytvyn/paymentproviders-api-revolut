using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for updating a subscription's renewal date.</summary>
public class SubscriptionUpdateRenewalDate
{
    /// <summary>The new renewal date for the subscription, expressed as a UTC date-time value. Must be set to a date later than the current renewal date; earlier dates are rejected.</summary>
    [JsonProperty("renewal_date")]
    public string? RenewalDate { get; set; }
}
