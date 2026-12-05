using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class ApplePayDomainsService
{
    private readonly RevolutTransport _transport;

    internal ApplePayDomainsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Register domain for Apple Pay. Register your website's domain to accept payments via Apple Pay. Before you call this endpoint, make sure that you have completed the following steps: 1. Download the latest domain validation file. 1. Upload the domain validation file to your website in the following folder <c>/.well-known/</c>. For example, if your website is <c>example.com</c>, the file should be available on <c>example.com/.well-known/apple-developer-merchantid-domain-association</c>, where <c>apple-developer-merchantid-domain-association</c> indicates the name of the file.</summary>
    public Task<RevolutResponse> RegisterAsync(ApplePayDomainsRegisterRequest? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ApplePayDomainsApi.Register(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Unregister domain for Apple Pay. Unregister your website from Apple Pay's registered domains.</summary>
    public Task<RevolutResponse> UnregisterAsync(ApplePayDomainsUnregisterRequest? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ApplePayDomainsApi.Unregister(request, _transport.Headers(requestOptions), cancellationToken));
}
