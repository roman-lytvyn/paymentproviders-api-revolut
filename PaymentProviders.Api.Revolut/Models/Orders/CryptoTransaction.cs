using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Details of a crypto transaction, including the transaction hash, status, and recipient information.</summary>
public class CryptoTransaction
{
    /// <summary>The public transaction hash of the crypto transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of the crypto transaction.</summary>
    /// <seealso cref="CryptoTransactionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The wallet ID of the recipient. At least one of the parameters: <c>recipient_user_id</c> or <c>recipient_wallet_id</c> is required.</summary>
    [JsonProperty("recipient_wallet_id")]
    public string? RecipientWalletId { get; set; }

    /// <summary>The user ID of the recipient. At least one of the parameters: <c>recipient_user_id</c> or <c>recipient_wallet_id</c> is required.</summary>
    [JsonProperty("recipient_user_id")]
    public string? RecipientUserId { get; set; }
}
