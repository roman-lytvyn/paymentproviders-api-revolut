using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class SynchronousWebhooksService
{
    private readonly RevolutTransport _transport;

    internal SynchronousWebhooksService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a synchronous webhook list. Retrieve a list of synchronous webhook objects. You can use this endpoint to see your different address validation endpoints registered to different locations. For more information about locations, see: Merchant API: Locations.</summary>
    public Task<RevolutResponse<List<SynchronousWebhook>>> ListAsync(RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SynchronousWebhooksApi.List(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Register address validation endpoint for Fast checkout. Use this endpoint to register a URL where Revolut can send shipping address(es) from a Revolut Pay customer for validation during the Fast checkout process. Revolut Pay can support Fast checkout for delivering goods. Once your customer selects a shipping address, Revolut needs to validate if the merchant (or their shipping partner) delivers to the address provided. This is done by contacting the merchant's backend and asking for such validation and information. In order for your backend to support Fast checkout, you need to: 1. Register an URL to handle address validation 1. Validate the shipping address sent to your backend 1. Respond with a JSON object containing the result of the validation Additionally, Revolut Pay can support multiple webhooks if you have multiple stores. For more information, see: - Manage multiple stores with Fast checkout - Merchant API: Locations To set up a webhook for tracking order completion, failure, error, etc. events, use the Webhooks endpoints.</summary>
    public Task<RevolutResponse<SynchronousWebhook>> RegisterAsync(SynchronousWebhookCreation? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SynchronousWebhooksApi.Register(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a synchronous webhook. Delete a specific synchronous webhook registration, based on its ID.</summary>
    public Task<RevolutResponse> DeleteAsync(string synchronousWebhookId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SynchronousWebhooksApi.Delete(synchronousWebhookId, _transport.Headers(requestOptions), cancellationToken));
}
