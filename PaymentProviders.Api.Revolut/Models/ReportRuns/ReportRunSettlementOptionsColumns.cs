namespace PaymentProviders.Api.Revolut.Models;

public static class ReportRunSettlementOptionsColumns
{
    public const string TransactionId = "transaction_id";

    public const string OrderId = "order_id";

    public const string OriginalOrderId = "original_order_id";

    public const string StartedDate = "started_date";

    public const string UpdatedDate = "updated_date";

    public const string CompletedDate = "completed_date";

    public const string PaymentCreatedDate = "payment_created_date";

    public const string PaymentCapturedDate = "payment_captured_date";

    public const string Type = "type";

    public const string State = "state";

    public const string Description = "description";

    public const string MerchantOrderExtRef = "merchant_order_ext_ref";

    public const string CustomerId = "customer_id";

    public const string Amount = "amount";

    public const string Currency = "currency";

    public const string SettlementAmount = "settlement_amount";

    public const string SettlementCurrency = "settlement_currency";

    public const string PaymentMethod = "payment_method";

    public const string FeeAmount = "fee_amount";

    public const string FeeCurrency = "fee_currency";

    public const string ProcessingFeeAmount = "processing_fee_amount";

    public const string ProcessingFeeCurrency = "processing_fee_currency";

    public const string BrowserUrl = "browser_url";

    public const string LocationId = "location_id";
}
