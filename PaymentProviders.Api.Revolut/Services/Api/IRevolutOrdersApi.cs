using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutOrdersApi
{
    [Get("/api/orders")]
    Task<ApiResponse<OrdersV3>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders")]
    Task<ApiResponse<OrderV8>> Create([Body] OrderCreationV8? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/orders/{orderId}")]
    Task<ApiResponse<OrderV8>> Get(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/orders/{orderId}")]
    Task<ApiResponse<OrderV8>> Update(string orderId, [Body] OrderUpdateV8? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders/{orderId}/increment-authorisation")]
    Task<ApiResponse<OrderV8>> IncrementAuthorisation(string orderId, [Body] IncrementalAuthorisationRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders/{orderId}/capture")]
    Task<ApiResponse<OrderV8>> Capture(string orderId, [Body] OrderCaptureV2? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders/{orderId}/cancel")]
    Task<ApiResponse<OrderV8>> Cancel(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders/{orderId}/refund")]
    Task<ApiResponse<OrderV8>> Refund(string orderId, [Body] OrderRefundV2? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/orders/{orderId}/payments")]
    Task<ApiResponse<List<PaymentRetrievalV3>>> ListPayments(string orderId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/orders/{orderId}/payments")]
    Task<ApiResponse<PaymentRetrieval>> Pay(string orderId, [Body] SavedPaymentMethod? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
