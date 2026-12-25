using System.Collections.Generic;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Models;

/// <summary>Optional query parameters of <c>Customers.ListPaymentMethodsAsync</c>.</summary>
public class CustomersListPaymentMethodsOptions
{
    /// <summary>If <c>true</c>, returns only the saved payment methods that can be used for merchant-initiated transactions (MIT).</summary>
    public bool? OnlyMerchant { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        RevolutQuery.From(null)
            .Add("only_merchant", OnlyMerchant)
            .Values;
}
