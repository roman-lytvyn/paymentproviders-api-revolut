using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Object containing information about crypto transactions associated with the order. Processing crypto on-ramp transactions with Revolut has additional compliance requirements. Please reach out to your account executive for additional details. Required data fields for crypto services: For <c>seller.address</c>, only <c>country_code</c> is required. The <c>seller.phone</c> field is optional. Note that these requirements can be extended on a case by case basis as decided by Revolut.</summary>
public class CryptoTransactionsV3
{
    /// <summary>Array of crypto transaction data associated with the order.</summary>
    [JsonProperty("transactions")]
    public List<CryptoTransaction>? Transactions { get; set; }

    /// <summary>Information about the crypto conversion affiliate. This should be provided when a customer completes a payment on a subseller's website rather than directly on the merchant's website, providing insight into the type of business conducted by the subseller. This needs to be provided only by crypto on-ramp providers for payments they are processing for conversion affiliates. For their own payments, <c>seller</c> can be omitted.</summary>
    [JsonProperty("seller")]
    public CryptoSeller? Seller { get; set; }
}
