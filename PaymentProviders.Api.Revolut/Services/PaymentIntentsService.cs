using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class PaymentIntentsService
{
    private readonly RevolutTransport _transport;

    internal PaymentIntentsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Create a payment intent. Create a payment intent to push a payment request to a specific Revolut Terminal device. This endpoint is used in push payments to Revolut Terminal integration, where a POS system sends payment requests to physical terminal devices. The terminal must be in Pay at Counter mode and assigned to the same location as the order. Requirements: - Order must be created with <c>channel: "pos"</c> and include a <c>location_id</c> - Terminal must be online, in <c>pos</c> operation mode, and assigned to the same location - Amount must match the order amount What happens next: - The payment request appears on the Revolut Terminal screen - Customer presents their card or device to complete payment - You should poll the payment intent status until it reaches a final state (<c>completed</c>, <c>cancelled</c>, or <c>failed</c>) - When the payment intent reaches <c>completed</c> state, use the returned <c>payment_id</c> to retrieve the final payment status For the complete push payments flow, see: Push payments to Revolut Terminal.</summary>
    public Task<RevolutResponse<PaymentIntent>> CreateAsync(string orderId, PaymentIntentCreation request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Create(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a payment intent. Retrieve the current state and details of a payment intent. This endpoint is used to poll the payment intent status after pushing a payment request to a Revolut Terminal. You should poll this endpoint repeatedly until the payment intent reaches a final state. Payment intent states: State - Description; <c>pending</c> - Payment intent created and sent to terminal, customer has not yet started interacting; <c>processing</c> - Customer is actively interacting with the terminal (e.g., inserting card, entering PIN); <c>completed</c> - Payment authorisation is complete, response includes a <c>payment_id</c> that you should use to retrieve the final payment status; <c>cancelled</c> - Payment intent was cancelled (by your system or by the customer on the terminal); <c>failed</c> - Payment intent failed due to technical issues (e.g., timeout, terminal became unavailable); - Poll every second while the state is <c>pending</c> or <c>processing</c> - Set a reasonable timeout (e.g., 60 seconds) to handle cases where the customer abandons the payment For the complete push payments flow, see: Push payments to Revolut Terminal.</summary>
    public Task<RevolutResponse<PaymentIntent>> GetAsync(string paymentIntentId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Get(paymentIntentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel a payment intent. Cancel a payment intent while it's still in <c>pending</c> state, before the customer has completed the payment. This is useful if the customer changes their mind or if there's an issue with the order before payment is completed. Requirements: - Payment intent must be in <c>pending</c> state - Cannot cancel payment intents that are already <c>completed</c>, <c>cancelled</c>, or <c>failed</c> For the complete push payments flow, see: Push payments to Revolut Terminal.</summary>
    public Task<RevolutResponse<PaymentIntent>> CancelAsync(string paymentIntentId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentIntentsApi.Cancel(paymentIntentId, _transport.Headers(requestOptions), cancellationToken));
}
