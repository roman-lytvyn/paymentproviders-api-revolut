using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>A list of saved payment methods associated with a customer.</summary>
public class CustomerPaymentMethodsV2
{
    /// <summary>Saved payment methods associated with this customer. Each entry represents a payment method authorised for future charges. Two types are supported: <c>card</c> (with full card details) and <c>revolut_pay</c> (covers both card-backed and account-to-account Revolut Pay variants). Use the <c>type</c> field on each item to identify the variant.</summary>
    [JsonProperty("payment_methods")]
    public List<PaymentMethodV4>? PaymentMethods { get; set; }
}
