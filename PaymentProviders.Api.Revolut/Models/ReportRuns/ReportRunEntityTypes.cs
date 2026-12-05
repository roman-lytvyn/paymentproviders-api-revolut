namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Select source entity families to be included in the report. Value - Description; <c>payment</c> - Include rows originating from payment settlement activity; <c>refund</c> - Include rows originating from refund activity; <c>dispute</c> - Include rows originating from dispute and chargeback activity; These values are filter input categories. They do not map 1:1 to the CSV <c>type</c> output column. For example, a settlement report filtered with <c>payment</c>, <c>refund</c>, and <c>dispute</c> can still return CSV <c>type</c> values such as <c>SETTLEMENT</c>, <c>REFUND</c>, <c>CHARGEBACK</c>, and <c>CHARGEBACK_REVERSAL</c>.</summary>
public static class ReportRunEntityTypes
{
    public const string Payment = "payment";

    public const string Refund = "refund";

    public const string Dispute = "dispute";
}
