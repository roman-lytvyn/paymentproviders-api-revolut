using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutSynchronousWebhooksApi
{
    [Get("/api/synchronous-webhooks")]
    Task<ApiResponse<List<SynchronousWebhook>>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/synchronous-webhooks")]
    Task<ApiResponse<SynchronousWebhook>> Register([Body] SynchronousWebhookCreation? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/synchronous-webhooks/{synchronousWebhookId}")]
    Task<ApiResponse<string>> Delete(string synchronousWebhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
