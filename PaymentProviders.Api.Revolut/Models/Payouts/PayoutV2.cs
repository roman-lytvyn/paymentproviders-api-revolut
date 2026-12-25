using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A payout from a Merchant account, including its state, amount, currency, and destination type. The <c>amount</c> and <c>currency</c> fields are available when the payout amount has been calculated. They can be absent while a payout is processing.</summary>
public class PayoutV2
{
    /// <summary>Permanent payout ID used for payouts operations.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The state of the payout.</summary>
    /// <seealso cref="PayoutState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The date and time the payout was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The destination of the payout funds when a merchant initiates a withdrawal from their merchant account. Destination type - Description; <c>business_account</c> - The funds were moved from the merchant account to the merchant's business account within the platform. This indicates an internal transfer, allowing the merchant to access the funds within their own business account; <c>external_account</c> - The funds were transferred to an external bank account or beneficiary outside the platform. This indicates a transfer to an external account, enabling the merchant to withdraw funds to external financial institutions; <c>settlement_account</c> - The funds were moved to the merchant's settlement account within the platform;</summary>
    /// <seealso cref="PayoutDestinationTypeV2"/>
    [JsonProperty("destination_type")]
    public string? DestinationType { get; set; }

    /// <summary>The total amount of the payout in minor currency units. For example, <c>7034</c> represents €70.34.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
