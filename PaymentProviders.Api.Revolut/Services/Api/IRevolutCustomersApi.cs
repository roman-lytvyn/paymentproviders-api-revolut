using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutCustomersApi
{
    [Get("/api/customers")]
    Task<ApiResponse<Customers>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/customers")]
    Task<ApiResponse<CustomerCreated>> Create([Body] CustomerCreationV2? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/customers/{customerId}")]
    Task<ApiResponse<CustomerV3>> Get(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/customers/{customerId}")]
    Task<ApiResponse<CustomerV3>> Update(string customerId, [Body] CustomerUpdateV2? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/customers/{customerId}")]
    Task<ApiResponse<string>> Delete(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/customers/{customerId}/payment-methods")]
    Task<ApiResponse<CustomerPaymentMethodsV2>> ListPaymentMethods(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/customers/{customerId}/payment-methods/{paymentMethodId}")]
    Task<ApiResponse<PaymentMethodV4>> GetPaymentMethod(string customerId, string paymentMethodId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/customers/{customerId}/payment-methods/{paymentMethodId}")]
    Task<ApiResponse<PaymentMethodV4>> UpdatePaymentMethod(string customerId, string paymentMethodId, [Body] PaymentMethodUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/customers/{customerId}/payment-methods/{paymentMethodId}")]
    Task<ApiResponse<string>> DeletePaymentMethod(string customerId, string paymentMethodId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
