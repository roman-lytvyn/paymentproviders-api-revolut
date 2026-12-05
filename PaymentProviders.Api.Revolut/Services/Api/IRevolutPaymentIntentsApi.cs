using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutPaymentIntentsApi
{
    [Post("/api/orders/{orderId}/payment-intents")]
    Task<ApiResponse<PaymentIntent>> Create(string orderId, [Body] PaymentIntentCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/payment-intents/{paymentIntentId}")]
    Task<ApiResponse<PaymentIntent>> Get(string paymentIntentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payment-intents/{paymentIntentId}/cancel")]
    Task<ApiResponse<PaymentIntent>> Cancel(string paymentIntentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
