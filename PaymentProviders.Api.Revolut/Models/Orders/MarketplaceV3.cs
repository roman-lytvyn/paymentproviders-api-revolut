using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>This object is required by Mastercard and Visa for merchants operating as marketplaces under the Merchant Category Code (MCC) <c>5262</c>. The marketplace object ensures compliance with the card schemes' regulations by providing detailed information about the seller involved in the transaction. These are the specific data field requirements for merchants who must provide marketplace data.</summary>
public class MarketplaceV3
{
    /// <summary>Information about the subseller on the marketplace platform.</summary>
    [JsonProperty("seller")]
    public MarketplaceSeller? Seller { get; set; }
}
