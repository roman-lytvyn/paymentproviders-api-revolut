namespace PaymentProviders.Api.Revolut.Models;

/// <summary>The method used to aggregate usage events over a billing cycle to calculate the chargeable amount. Value - Behaviour; <c>sum</c> - Totals all reported usage events during the cycle. Use for cumulative metrics (e.g., API calls, data transferred); <c>latest</c> - Uses the most recently reported value at the end of the cycle. If no usage is reported in a cycle, <c>0</c> is used — values do not carry over from previous cycles. Use for gauge-style metrics (e.g., active seats); <c>max</c> - Uses the peak value reported during the cycle. Use for capacity-based billing (e.g., max concurrent connections);</summary>
public static class UsageAggregationMethod
{
    public const string Sum = "sum";

    public const string Latest = "latest";

    public const string Max = "max";
}
