namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The operation mode of the terminal. Value - Description; <c>pos</c> - Returns only terminals in Pay at Counter mode; <c>payment_acceptance</c> - Returns only terminals in standard checkout mode;</summary>
public static class TerminalOperationMode
{
    public const string Pos = "pos";

    public const string PaymentAcceptance = "payment_acceptance";
}
