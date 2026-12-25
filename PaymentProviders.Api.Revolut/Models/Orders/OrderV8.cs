using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>An order object with its current state, amount, and payment details. Use its unique <c>id</c> to retrieve, capture, cancel, or refund the order.</summary>
public class OrderV8
{
    /// <summary>Permanent order ID used to retrieve, capture, cancel, or refund an order after authorization.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Temporary ID for the order, which expires when the payment is authorised. The order <c>token</c> is used for token-based initialisation, and is returned by the <c>createOrder</c> callback in the following payment methods: - Embedded Checkout - Revolut Pay - Apple Pay and Google Pay - Pay by Bank</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>The type of the order.</summary>
    /// <seealso cref="OrderTypeV2"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The state of the order in its lifecycle. State - Description; <c>pending</c> - Order created, awaiting payment; <c>processing</c> - Payment is being processed; <c>authorised</c> - Payment authorised but not yet captured (for manual capture); <c>completed</c> - Payment successfully captured and settled; <c>cancelled</c> - Order was cancelled; <c>failed</c> - Payment failed; For more information, see: Order and payment lifecycle</summary>
    /// <seealso cref="OrderState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The date and time the order was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The date and time the order was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The description of the order.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The capture mode of the order. <c>automatic</c> is used by default. Parameter value - Description; <c>automatic</c> - The order is captured automatically after payment authorisation; <c>manual</c> - The order is not captured automatically. You must manually capture the order later; For more information, see Capture an order.</summary>
    /// <seealso cref="CaptureModeV2"/>
    [JsonProperty("capture_mode")]
    public string? CaptureMode { get; set; }

    /// <summary>The type of authorisation for the order. Used with manual capture mode. If omitted, <c>final</c> is used by default. Pre-authorisation Pre-authorisation allows you to reserve funds on a customer's card without immediately capturing them. This is useful for scenarios like: - Hotel bookings where the final amount may vary - Car rentals where additional charges may apply - Deposits that need to be held temporarily Parameter value - Description; <c>final</c> - Standard authorisation for immediate or near-immediate capture; <c>pre_authorisation</c> - Reserve funds for later capture, used with manual capture mode; Pre-authorisation must be used with <c>capture_mode: manual</c>. For more information, see Capture an order.</summary>
    /// <seealso cref="AuthorisationType"/>
    [JsonProperty("authorisation_type")]
    public string? AuthorisationType { get; set; }

    /// <summary>Automatic cancellation period for uncaptured orders, specified in ISO 8601 format. After this period, the authorised payment is automatically cancelled and the order is cancelled. Maximum: 7 days = <c>P7D</c>. The following limitations apply: - Cannot be a negative value. - Cannot be updated if the new value is less than or equal to the elapsed time since authorisation. Failing scenario: - Original value: 7 days - Time since authorisation: 3 days - Update value: 2 days In this scenario, an error is returned. Successful scenario: - Original value: 7 days - Time since authorisation: 3 days - Update value: 4 days In this scenario, the parameter can be updated. - Cannot be updated if cancellation is ≤ 30 minutes away. Failing scenario: - Original value: 12 hours - Time since authorisation: 11 hours 40 minutes In this scenario, an error is returned. Successful scenario: - Original value: 12 hours - Time since authorisation: 11 hours 20 minutes In this scenario, the parameter can be updated.</summary>
    [JsonProperty("cancel_authorised_after")]
    public string? CancelAuthorisedAfter { get; set; }

    /// <summary>The order total expressed in minor currency units, according to the ISO 4217 standard. For example, <c>7034</c> in <c>EUR</c> corresponds to €70.34. - Conversion between major and minor units varies by currency. For instance, <c>100</c> minor units equal £1.00 in <c>GBP</c>, whereas in <c>ISK</c> they represent 100 units. For more details, see the ISO 4217 standard. - If <c>line_items</c> are provided, the order <c>amount</c> must equal the sum of all line items' <c>total_amount</c>. - For card payments with a non-zero amount, the order <c>amount</c> must be at least $0.005 (or equivalent in different currencies, calculated using Revolut's exchange rate on the payment date). Otherwise, card payments can't be performed.</summary>
    [JsonProperty("amount")]
    public long? Amount { get; set; }

    /// <summary>The amount not yet paid for a given order (in minor currency units). For example, <c>7034</c> represents €70.34. The value in this field may differ from <c>amount</c> if there are partial payments associated with the order.</summary>
    [JsonProperty("outstanding_amount")]
    public long? OutstandingAmount { get; set; }

    /// <summary>The amount that was refunded from the order (in minor currency units). For example, <c>7034</c> represents €70.34. This applies to orders that have been refunded (i.e., orders of type <c>payment</c> that have a related <c>refund</c> order).</summary>
    [JsonProperty("refunded_amount")]
    public long? RefundedAmount { get; set; }

    /// <summary>ISO 4217 currency code in upper case. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>ISO 4217 currency code in upper case. If <c>settlement_currency</c> is different from the value of <c>currency</c>, the money will be exchanged when the amount is settled to your merchant account. In case of a refund or chargeback, the money will be exchanged to the order's initial <c>currency</c>. If <c>settlement_currency</c> is not specified, this value is taken from <c>currency</c>. For more information about the supported currencies, see: Help Center.</summary>
    [JsonProperty("settlement_currency")]
    public string? SettlementCurrency { get; set; }

    /// <summary>Object containing information about a customer. If you have it, we strongly advise providing at least either <c>id</c>, <c>phone</c>, or <c>email</c>. Using the Customers operations, you can manage customer instances. The following behaviours apply to different use cases: Use case - API behavior; Existing customer - If <c>id</c> was provided, we ignore other customer details and associate the customer with the order. If either <c>email</c>, <c>phone</c>, or <c>full_name</c> was provided (without an existing customer's <c>id</c>), we always create a new customer, irrespective of another, existing customer object having the same details; New customer - If either <c>email</c>, <c>phone</c>, or <c>full_name</c> was provided, we create a new customer, irrespective of another customer object having the same details. If <c>id</c> of a non-existent customer was provided, we return a <c>404</c> error, irrespective of other details provided; To avoid unintentional duplication of customer records, search for an existing customer by email or phone using the List customers endpoint first, then provide <c>customer.id</c> in the order. A <c>customer</c> with an <c>email</c> is only necessary if you want to save the customer's payment details with the Revolut Checkout Widget, or accept Revolut Pay payments with a card payment source. For one-off payments — including card payments and Revolut Pay payments made with the customer's Revolut account balance — you don't need a <c>customer</c> object or an <c>email</c>: for Revolut Pay account payments, the customer's Revolut profile email is used automatically. If you accept card payments with the Revolut Checkout Widget, the widget still collects the customer's name and email in its payment flow, even for one-off payments.</summary>
    [JsonProperty("customer")]
    public CustomerV2? Customer { get; set; }

    /// <summary>The details of all the payments that have been made towards this order (successful or unsuccessful). If no payment attempts have been submitted towards this order, this array is omitted from the response.</summary>
    [JsonProperty("payments")]
    public List<PaymentV3>? Payments { get; set; }

    /// <summary>History of incremental authorisation attempts for this order. Only present for orders with <c>authorisation_type: pre_authorisation</c>. Contains all increment attempts in chronological order.</summary>
    [JsonProperty("incremental_authorisations")]
    public List<IncrementalAuthorisation>? IncrementalAuthorisations { get; set; }

    /// <summary>Unique ID representing the location where merchants sells products. For more information, see: Locations.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Additional information to track your orders in your system, by providing custom metadata using <c>"" : ""</c> pairs. Restrictions: - Both keys and values must be <c>string</c>s - Values cannot be <c>null</c>. - Max number of key-value pairs: <c>50</c> - Max length of values: <c>500</c> characters - Format of keys: Must start with a letter and contain only letters, digits, and underscores. Max 40 characters. Pattern: <c>^[a-zA-Z][a-zA-Z\\d_]{0,39}$</c></summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Object containing industry-specific information associated with the order. You can provide data for one or multiple industries in a single order. In the following cases, industry-specific info is required. Omitting this information may trigger additional scrutiny and risk mitigation actions by the Revolut risk team. Transaction type - Required for; <c>airline</c> - Airlines and Online Travel Agencies (OTAs); <c>car_rental</c> - Car Rental Merchants and Online Travel Agencies (OTAs); <c>crypto</c> - Crypto merchants; <c>marketplace</c> - Marketplace merchants; <c>event</c> - Event ticket sellers; <c>lodging</c> - Lodging providers;</summary>
    [JsonProperty("industry_data")]
    public IndustryDataV3? IndustryData { get; set; }

    /// <summary>Object for providing additional information stored in the merchant's order management system.</summary>
    [JsonProperty("merchant_order_data")]
    public MerchantOrderDataV2? MerchantOrderData { get; set; }

    /// <summary>Object containing information about upcoming payments associated with the order.</summary>
    [JsonProperty("upcoming_payment_data")]
    public UpcomingPayment? UpcomingPaymentData { get; set; }

    /// <summary>Link to a checkout page hosted by Revolut.</summary>
    [JsonProperty("checkout_url")]
    public string? CheckoutUrl { get; set; }

    /// <summary>The URL your customer will be redirected to after completing a payment flow. - Hosted Checkout Page (<c>checkout_url</c>): This is the post-success URL - the customer is redirected only after a successful payment. - Embedded Revolut Pay (Revolut Checkout widget): This URL is used for all redirect outcomes - success, failure, and cancellation. - Must be a valid URI as defined by RFC 3986 - URI scheme is required and must be either <c>http</c> or <c>https</c> - URI host is required and cannot be <c>localhost</c> or an IP address - Max length: <c>2000</c> - Reserved or invalid characters must be percent-encoded (for example, use <c>%20</c> instead of a space) - Revolut Pay will not appear in the widget on mobile devices unless redirect targets are configured - either via this <c>redirect_url</c> parameter or the SDK-level <c>revolutPayOptions.mobileRedirectUrls</c> option. - If <c>redirect_url</c> is set on the order, it takes precedence over <c>revolutPayOptions.mobileRedirectUrls</c> and is used for all redirect outcomes (success, failure, cancel). For more information, see: - Hosted Checkout Page: Custom redirection - Revolut Checkout: Configure mobile redirects</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }

    /// <summary>Details about the shipping related to the order, including address, contact information, and individual shipments. Required for merchants shipping physical goods. Omitting this information may trigger additional scrutiny and risk mitigation actions by Revolut.</summary>
    [JsonProperty("shipping")]
    public Shipping? Shipping { get; set; }

    /// <summary>The enforce challenge mode. <c>automatic</c> is used by default. Parameter value - Description; <c>automatic</c> - The payments created for an order will have challenge requirement calculated by our fraud mechanisms. Not all payments will trigger a 3DS challenge; <c>forced</c> - The payments created for an order will always require a 3DS challenge. Currently only supported for card payments;</summary>
    /// <seealso cref="EnforceChallengeV2"/>
    [JsonProperty("enforce_challenge")]
    public string? EnforceChallenge { get; set; }

    /// <summary>An array of line items included in the order. Each line item represents an individual product or service, along with its quantity, price, taxes, and discounts. Required for merchants collecting payment for one or multiple products/services in one transaction. Omitting this information may trigger additional scrutiny and risk mitigation actions by Revolut.</summary>
    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }

    /// <summary>You can set a dynamic statement descriptor for your orders by providing a custom suffix. A statement descriptor is the text shown on cardholders' bank or card statements, helping them recognise a transaction or merchant. This field can be used to send extra information with the statement descriptor for card transactions. The complete descriptor is built using the following format: <c>{base}*{suffix}</c>, where: - <c>{base}</c> is the existing descriptor configured in the Revolut Business dashboard (Settings &gt; Business account &gt; Merchant profile &gt; Statement descriptor). - <c>{suffix}</c> is defined by the <c>statement_descriptor_suffix</c> field. - If the combined descriptor's length (base + suffix) exceeds the character limits of card scheme providers, the final value will be truncated. For example if the limit is 22 characters, the base descriptor is <c>"base"</c> and the suffix is <c>"testdescriptorsuffix"</c>, the final descriptor becomes <c>"base*testdescriptorsuf"</c>. - The final statement descriptor shown on a cardholder's statement may vary by issuing bank, as some banks apply their own custom formatting or truncation rules.</summary>
    [JsonProperty("statement_descriptor_suffix")]
    public string? StatementDescriptorSuffix { get; set; }

    /// <summary>The unique ID of the original order that was refunded and this refund is associated with. You can use this ID to get more information about the related order using the Retrieve an order operation. This field is only returned for orders with <c>type: refund</c>.</summary>
    [JsonProperty("related_order_id")]
    public string? RelatedOrderId { get; set; }

    /// <summary>Subscription details linked to the order. Use this object to match an order with its underlying subscription and understand the billing context in which the order was created. Only present on orders created by a subscription.</summary>
    [JsonProperty("subscription_data")]
    public SubscriptionData? SubscriptionData { get; set; }
}
