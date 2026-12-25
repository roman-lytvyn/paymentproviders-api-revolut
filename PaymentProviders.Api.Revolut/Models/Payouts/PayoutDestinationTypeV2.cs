namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The destination of the payout funds when a merchant initiates a withdrawal from their merchant account. Destination type - Description; <c>business_account</c> - The funds were moved from the merchant account to the merchant's business account within the platform. This indicates an internal transfer, allowing the merchant to access the funds within their own business account; <c>external_account</c> - The funds were transferred to an external bank account or beneficiary outside the platform. This indicates a transfer to an external account, enabling the merchant to withdraw funds to external financial institutions; <c>settlement_account</c> - The funds were moved to the merchant's settlement account within the platform;</summary>
public static class PayoutDestinationTypeV2
{
    public const string BusinessAccount = "business_account";

    public const string ExternalAccount = "external_account";

    public const string SettlementAccount = "settlement_account";
}
