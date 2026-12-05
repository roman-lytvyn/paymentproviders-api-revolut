using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutPaymentsApi
{
    [Get("/api/payments/{paymentId}")]
    Task<ApiResponse<PaymentRetrievalV3>> Get(string paymentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
