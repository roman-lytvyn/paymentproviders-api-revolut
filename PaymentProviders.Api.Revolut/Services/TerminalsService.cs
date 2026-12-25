using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class TerminalsService
{
    private readonly RevolutTransport _transport;

    internal TerminalsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve terminal list. Retrieve a list of Revolut Terminal devices available to the merchant. This endpoint is primarily used for push payments to Revolut Terminal integration, allowing POS systems to discover available terminals at a specific location and in the correct operation mode. For push payments integration, use the <c>operation_mode=pos</c> query parameter to filter only terminals in Pay at Counter mode that are ready to receive payment intents. For more information about integration, see: Push payments to Revolut Terminal.</summary>
    public Task<RevolutResponse<TerminalsResponse>> ListAsync(TerminalsListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TerminalsApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
