using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class WebhooksService
{
    private readonly RevolutTransport _transport;

    internal WebhooksService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a webhook list. Get a list of webhooks that you are currently subscribed to.</summary>
    public Task<RevolutResponse<RevolutWebhooks>> ListAsync(RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.List(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a webhook. Set up a webhook URL so that the Merchant API can push event notifications to the specified URL. Events are delivered to the <c>url</c> provided in the request body - see the Webhook event operation for the payload schema. Merchants can register a maximum of 10 webhook URLs. If you attempt to register more than 10, the API will return a <c>422 - Unprocessable Content</c> error. Ensure your webhook registrations are necessary and within the allowed limit.</summary>
    public Task<RevolutResponse<WebhookV2>> CreateAsync(WebhookCreation? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a webhook. Get the details of a specific webhook, including its <c>signing_secret</c>.</summary>
    public Task<RevolutResponse<WebhookV2>> GetAsync(string webhookId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Get(webhookId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a webhook. Update the URL or events for a specific webhook. All request body fields are optional. Only the fields provided will be updated.</summary>
    public Task<RevolutResponse<WebhookV2>> UpdateAsync(string webhookId, WebhookUpdate? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Update(webhookId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a webhook. Delete a webhook so that events are no longer sent to the specified URL.</summary>
    public Task<RevolutResponse> DeleteAsync(string webhookId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebhooksApi.Delete(webhookId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Rotate a webhook signing secret. Rotate the <c>signing_secret</c> for a specific webhook. The updated signing secret is returned in the response as part of the full webhook object. For more information, see Tutorials: Verify the payload signature.</summary>
    public Task<RevolutResponse<WebhookV2>> RotateSigningSecretAsync(string webhookId, WebhooksRotateSigningSecretRequest? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.RotateSigningSecret(webhookId, request, _transport.Headers(requestOptions), cancellationToken));
}
