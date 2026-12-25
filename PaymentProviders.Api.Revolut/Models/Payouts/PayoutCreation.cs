using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Request body for creating an internal payout from a Merchant account to a business account. The payout transfers the full available balance from the merchant account pocket for the specified <c>source_currency</c>. The payout amount is calculated during processing, which is why the <c>amount</c> and <c>currency</c> fields are absent from the response while the payout is in the <c>processing</c> state.</summary>
public class PayoutCreation
{
    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>The type of account that receives the payout. Only internal payouts to business accounts are supported.</summary>
    [JsonProperty("destination_type")]
    public string? DestinationType { get; set; }

    /// <summary>The ID of the business account that receives the payout.</summary>
    [JsonProperty("destination_account_id")]
    public string? DestinationAccountId { get; set; }
}
