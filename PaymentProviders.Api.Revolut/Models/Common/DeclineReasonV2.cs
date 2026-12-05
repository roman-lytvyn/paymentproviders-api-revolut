namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The reason for a <c>failed</c> or <c>declined</c> payment. A failed or declined payment can result from multiple reasons. To learn more, check our failure reasons.</summary>
public static class DeclineReasonV2
{
    public const string _3dsChallengeAbandoned = "3ds_challenge_abandoned";

    public const string _3dsChallengeFailed = "3ds_challenge_failed";

    public const string _3dsChallengeFailedManually = "3ds_challenge_failed_manually";

    public const string AuthenticationRequired = "authentication_required";

    public const string CardNotEnrolledToThreeDs = "card_not_enrolled_to_three_ds";

    public const string CardholderNameMissing = "cardholder_name_missing";

    public const string CurrencyNotSupported = "currency_not_supported";

    public const string CustomerChallengeAbandoned = "customer_challenge_abandoned";

    public const string CustomerChallengeFailed = "customer_challenge_failed";

    public const string CustomerDateOfBirthMismatch = "customer_date_of_birth_mismatch";

    public const string CustomerNameMismatch = "customer_name_mismatch";

    public const string CustomerVerificationFailed = "customer_verification_failed";

    public const string CustomerWalletLimitsExceeded = "customer_wallet_limits_exceeded";

    public const string DoNotHonour = "do_not_honour";

    public const string ExpiredCard = "expired_card";

    public const string HighRisk = "high_risk";

    public const string InsufficientFunds = "insufficient_funds";

    public const string InsufficientRefundableAmount = "insufficient_refundable_amount";

    public const string InvalidAccount = "invalid_account";

    public const string InvalidAddress = "invalid_address";

    public const string InvalidAmount = "invalid_amount";

    public const string InvalidCard = "invalid_card";

    public const string InvalidCountry = "invalid_country";

    public const string InvalidCvv = "invalid_cvv";

    public const string InvalidEmail = "invalid_email";

    public const string InvalidExpiry = "invalid_expiry";

    public const string InvalidMerchant = "invalid_merchant";

    public const string InvalidPhone = "invalid_phone";

    public const string InvalidPin = "invalid_pin";

    public const string InvalidTransaction = "invalid_transaction";

    public const string IssuerDecline = "issuer_decline";

    public const string IssuerNotAvailable = "issuer_not_available";

    public const string LawViolation = "law_violation";

    public const string LostCard = "lost_card";

    public const string NewCardNotUnblocked = "new_card_not_unblocked";

    public const string NoCommonSupportedThreeDsVersion = "no_common_supported_three_ds_version";

    public const string NoSuchIssuer = "no_such_issuer";

    public const string PaymentAttemptBlocked = "payment_attempt_blocked";

    public const string PickUpCard = "pick_up_card";

    public const string PinRequired = "pin_required";

    public const string PinTryExceeded = "pin_try_exceeded";

    public const string RejectedByCustomer = "rejected_by_customer";

    public const string RestrictedCard = "restricted_card";

    public const string SecurityViolation = "security_violation";

    public const string StolenCard = "stolen_card";

    public const string SuspectedFraud = "suspected_fraud";

    public const string TechnicalError = "technical_error";

    public const string TransactionNotAllowed = "transaction_not_allowed";

    public const string TransactionNotAllowedForCardholder = "transaction_not_allowed_for_cardholder";

    public const string Unknown = "unknown";

    public const string UnknownCard = "unknown_card";

    public const string WithdrawalFrequencyExceeded = "withdrawal_frequency_exceeded";

    public const string WithdrawalLimitExceeded = "withdrawal_limit_exceeded";
}
