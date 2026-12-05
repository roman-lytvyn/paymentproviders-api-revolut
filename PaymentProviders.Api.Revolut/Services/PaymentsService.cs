using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class PaymentsService
{
    private readonly RevolutTransport _transport;

    internal PaymentsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve payment details. Retrieve information about a specific payment, based on the payment's ID. Use this endpoint to track a payment's lifecycle, for example: - When you develop a 1-click checkout process - When you build a subscription management system</summary>
    public Task<RevolutResponse<PaymentRetrievalV3>> GetAsync(string paymentId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));
}
