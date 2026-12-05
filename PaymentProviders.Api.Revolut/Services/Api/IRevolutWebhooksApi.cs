using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutWebhooksApi
{
    [Get("/api/webhooks")]
    Task<ApiResponse<RevolutWebhooks>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/webhooks")]
    Task<ApiResponse<WebhookV2>> Create([Body] WebhookCreation? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/webhooks/{webhookId}")]
    Task<ApiResponse<WebhookV2>> Get(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/webhooks/{webhookId}")]
    Task<ApiResponse<WebhookV2>> Update(string webhookId, [Body] WebhookUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/webhooks/{webhookId}")]
    Task<ApiResponse<string>> Delete(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/webhooks/{webhookId}/rotate-signing-secret")]
    Task<ApiResponse<WebhookV2>> RotateSigningSecret(string webhookId, [Body] WebhooksRotateSigningSecretRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
