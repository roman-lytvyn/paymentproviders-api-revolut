namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Provides additional granularity about the dispute state. It details the progression of the dispute process, showing the current stage or phase. Parameter value - Description; <c>new</c> - The dispute has been recently created and is in the initial phase, awaiting further processing; <c>lost_expired</c> - The dispute has been lost due to expiration, likely because the merchant did not respond within the required timeframe; <c>pre_arbitration</c> - The dispute is in the pre-arbitration phase, where preliminary evidence is being gathered before a formal arbitration process; <c>won_pre_arbitration</c> - The merchant secured a win during the pre-arbitration phase based on the evidence provided; <c>lost_pre_arbitration</c> - The dispute was lost during the pre-arbitration phase, indicating that the preliminary review did not favor the merchant; <c>lost_accepted</c> - The loss has been accepted as final, implying that no further contestation is likely or needed; <c>arbitration</c> - The dispute has escalated to the arbitration stage, where a neutral third party is reviewing the evidence; <c>won_arbitration</c> - The merchant won the dispute during the arbitration process; <c>lost_arbitration</c> - The merchant lost the dispute during the arbitration process;</summary>
public static class DisputeSubstate
{
    public const string Arbitration = "arbitration";

    public const string LostAccepted = "lost_accepted";

    public const string LostArbitration = "lost_arbitration";

    public const string LostExpired = "lost_expired";

    public const string LostPreArbitration = "lost_pre_arbitration";

    public const string LostRepresentment = "lost_representment";

    public const string New = "new";

    public const string PreArbitration = "pre_arbitration";

    public const string Representment = "representment";

    public const string WonArbitration = "won_arbitration";

    public const string WonPreArbitration = "won_pre_arbitration";

    public const string WonRepresentment = "won_representment";

    public const string WonReversal = "won_reversal";
}
