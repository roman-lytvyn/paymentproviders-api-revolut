using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The details of the payment method used to make the payment.</summary>
public class PaymentMethodV2
{
    /// <summary>ID of the saved payment method. The <c>id</c> parameter is only returned when the payment method is saved.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of payment method used to pay for the order. Available values: Payment method <c>type</c> - Description; <c>apple_pay</c> - The customer paid the order using Apple Pay; <c>card</c> - The customer paid the order using their credit or debit card; <c>google_pay</c> - The customer paid the order using Google Pay; <c>revolut_pay_card</c> - The customer paid the order via Revolut Pay using their credit or debit card; <c>revolut_pay_account</c> - The customer paid the order via Revolut Pay using their Revolut account; <c>sepa_direct_debit</c> - The customer paid the order using SEPA Direct Debit;</summary>
    /// <seealso cref="PaymentMethodType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The type of the card.</summary>
    /// <seealso cref="PaymentMethodV2CardBrand"/>
    [JsonProperty("card_brand")]
    public string? CardBrand { get; set; }

    /// <summary>The type of card funding.</summary>
    /// <seealso cref="PaymentMethodV2Funding"/>
    [JsonProperty("funding")]
    public string? Funding { get; set; }

    /// <summary>Indicates whether the customer paid with a commercial payment method, for example a business card or a commercial Revolut account. If the commercial classification is unavailable, the field is omitted for card payments and returned as <c>false</c> for Revolut Pay account payments.</summary>
    [JsonProperty("commercial")]
    public bool? Commercial { get; set; }

    /// <summary>The 2-letter country code of the country where the card was issued.</summary>
    [JsonProperty("card_country_code")]
    public string? CardCountryCode { get; set; }

    /// <summary>The BIN of the card.</summary>
    [JsonProperty("card_bin")]
    public string? CardBin { get; set; }

    /// <summary>The last four digits of the card number.</summary>
    [JsonProperty("card_last_four")]
    public string? CardLastFour { get; set; }

    /// <summary>The expiry date of the card in the format of MM/YY.</summary>
    [JsonProperty("card_expiry")]
    public string? CardExpiry { get; set; }

    /// <summary>The name of the cardholder.</summary>
    [JsonProperty("cardholder_name")]
    public string? CardholderName { get; set; }

    /// <summary>The details of the check for card payment. Only for orders with successful payments.</summary>
    [JsonProperty("checks")]
    public CardChecksV2? Checks { get; set; }

    /// <summary>The authorisation code (or auth code) is a short, alphanumeric code returned by the cardholder's issuing bank to the merchant's terminal or payment gateway. It serves as confirmation that the transaction has been approved and funds are available.</summary>
    [JsonProperty("authorisation_code")]
    public string? AuthorisationCode { get; set; }

    /// <summary>Acquirer Reference Number (ARN) of the payment. Only returned for refund payments made by a card.</summary>
    [JsonProperty("arn")]
    public string? Arn { get; set; }

    /// <summary>The date and time by which the payment must be captured. For pre-authorisation orders, this deadline is intentionally set one day before the card scheme's authorisation validity expires, to allow time for payment clearing. After this deadline, the authorised funds may be automatically released by the card issuer.</summary>
    [JsonProperty("capture_deadline")]
    public string? CaptureDeadline { get; set; }

    /// <summary>The hardware identifier of the Revolut Terminal device used to process the payment. Only present for card-present transactions processed via Revolut Terminal.</summary>
    [JsonProperty("terminal_hardware_id")]
    public string? TerminalHardwareId { get; set; }

    /// <summary>A unique identifier for a payment method, always 44 characters long. This fingerprint can be used to uniquely identify various payment methods. Fingerprint generation Payment method - Description; All payment methods - A fingerprint is generated for all payment methods, including cards, Revolut Pay (card, account-to-account payments), Apple Pay, and Google Pay; Cards (Revolut Pay &amp; Card Gateway) - For cards, the fingerprint is based on the PAN. Cards processed via Revolut Pay and our card gateway will share the same fingerprint. Renewed cards (new expiry/CVV) retain the same fingerprint for efficient blocking; Apple Pay &amp; Google Pay - Since Apple Pay and Google Pay provide us Device PANs (DPAN), the fingerprint is based on the DPAN provided by Apple/Google, not the connected card's PAN. This means that a new DPAN (and fingerprint) is generated for cards in case they are re-added to the customer's digital wallet, or added to different devices; Detecting duplicate payment methods Fingerprints are a valuable tool for detecting duplicate payment methods by identifying if a payment method has been seen before. This capability, in turn, helps in preventing various types of misuse (e.g., exploitation of free trials, or association with known problematic accounts, which can be a form of fraud). To effectively use fingerprints for this purpose, you will need to create and maintain your own lists (e.g., blocklists of known problematic fingerprints, allowlists for trusted customers, or tracking frequently used fingerprints). The ideal way to utilise fingerprints is by combining them with a manual capture process. While automatic capture with subsequent refunds for problematic payments is possible, manual capture based on fingerprint validation is recommended. During your manual capture workflow, after a payment was authorised: - Check the fingerprint status by comparing it against your maintained lists and internal business rules. - If you decide to proceed with the payment (e.g., the fingerprint is not on a blocklist, or matches a trusted customer's previous payment method): Capture the order. - If you decide not to proceed with the payment (e.g., the fingerprint matches a known fraudulent fingerprint, or exhibits suspicious patterns): Cancel the order.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>The Network Transaction ID (NTI) is a unique identifier assigned by the card scheme (e.g., Visa or Mastercard) to a card transaction. It can be used to trace the transaction across the payment network, link recurring or instalment payments to the original authorisation, and support dispute resolution.</summary>
    [JsonProperty("network_transaction_id")]
    public string? NetworkTransactionId { get; set; }

    /// <summary>The last four digits of the debtor's IBAN.</summary>
    [JsonProperty("debtor_iban_last_four")]
    public string? DebtorIbanLastFour { get; set; }

    /// <summary>The full name of the debtor as provided in the mandate.</summary>
    [JsonProperty("debtor_name")]
    public string? DebtorName { get; set; }

    /// <summary>The unique mandate reference generated by Revolut. Include this in pre-debit notifications sent to your customers.</summary>
    [JsonProperty("mandate_reference")]
    public string? MandateReference { get; set; }
}
