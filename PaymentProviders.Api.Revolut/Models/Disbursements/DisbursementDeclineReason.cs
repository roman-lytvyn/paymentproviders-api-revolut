namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The reason the disbursement was declined. Only returned when the state is <c>declined</c>. Value - Description; <c>merchant_pocket_not_found</c> - The merchant currency pocket for the disbursement currency was not found; <c>insufficient_funds</c> - The merchant account does not have enough funds for the disbursement currency; <c>high_risk</c> - The disbursement was flagged as high risk; <c>unknown</c> - The disbursement was declined for an unknown reason; <c>technical_error</c> - The disbursement failed due to a technical error; <c>pick_up_card</c> - The card scheme declined the disbursement and requested the card to be picked up; <c>do_not_honour</c> - The card scheme declined the disbursement; <c>invalid_amount</c> - The card scheme rejected the disbursement amount; <c>invalid_card</c> - The card number is invalid; <c>expired_card</c> - The card is expired; <c>transaction_not_allowed_for_cardholder</c> - The cardholder is not allowed to receive this disbursement; <c>restricted_card</c> - The card is restricted and cannot receive disbursements; <c>suspected_fraud</c> - The disbursement is suspected of being fraudulent; <c>issuer_not_available</c> - The card issuer is currently unavailable to authorize the disbursement; <c>withdrawal_frequency_exceeded</c> - The frequency of withdrawals to the card has exceeded the allowed limit; <c>law_violation</c> - The disbursement violates legal regulations; <c>security_violation</c> - The disbursement violates security protocols; <c>invalid_transaction</c> - The disbursement is invalid; <c>new_card_not_unblocked</c> - The new card has not been unblocked by the issuer; <c>rejected_by_customer</c> - The disbursement was rejected by the cardholder;</summary>
public static class DisbursementDeclineReason
{
    public const string MerchantPocketNotFound = "merchant_pocket_not_found";

    public const string InsufficientFunds = "insufficient_funds";

    public const string HighRisk = "high_risk";

    public const string Unknown = "unknown";

    public const string TechnicalError = "technical_error";

    public const string PickUpCard = "pick_up_card";

    public const string DoNotHonour = "do_not_honour";

    public const string InvalidAmount = "invalid_amount";

    public const string InvalidCard = "invalid_card";

    public const string ExpiredCard = "expired_card";

    public const string TransactionNotAllowedForCardholder = "transaction_not_allowed_for_cardholder";

    public const string RestrictedCard = "restricted_card";

    public const string SuspectedFraud = "suspected_fraud";

    public const string IssuerNotAvailable = "issuer_not_available";

    public const string WithdrawalFrequencyExceeded = "withdrawal_frequency_exceeded";

    public const string LawViolation = "law_violation";

    public const string SecurityViolation = "security_violation";

    public const string InvalidTransaction = "invalid_transaction";

    public const string NewCardNotUnblocked = "new_card_not_unblocked";

    public const string RejectedByCustomer = "rejected_by_customer";
}
