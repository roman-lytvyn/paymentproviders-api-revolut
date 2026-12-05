using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class DisbursementsService
{
    private readonly RevolutTransport _transport;

    internal DisbursementsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a disbursement list. Retrieve disbursements from your merchant account. You can also use the query parameters for: Filtering - Pagination; Filter the disbursements that you want to retrieve, for example, only retrieve the disbursements with a specific state. Parameters used for filtering: <c>from</c> <c>to</c> <c>state</c> - Control the number of disbursements returned per page. Parameters used for pagination: <c>limit</c> <c>page_token</c> ;</summary>
    public Task<RevolutResponse<Disbursements>> ListAsync(DisbursementsListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisbursementsApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a disbursement. Send money from your merchant account to a customer's card or Revolut Pay account, for example to pay out winnings or refund a deposit. The disbursement destination can be a card, provided as raw card details or through the customer's Apple Pay or Google Pay wallet, or a payment method previously saved for the customer. To save a card for future disbursements, set <c>save</c> to <c>true</c> in the card destination and provide the <c>customer</c> object. Apple Pay and Google Pay destinations cannot be saved for future disbursements. You can link the disbursement to the customer's original payment by providing <c>initial_payment_id</c>. When provided, the disbursement currency must match the currency of the initial payment, and the amount must not exceed 10 times the initial payment amount. This operation is available to merchants with the gambling merchant category code (MCC 7995) only. If you collect and pass raw card details, you must be PCI DSS compliant. A disbursement is asynchronous. Track its state with the Retrieve a disbursement endpoint, or by subscribing to the <c>DISBURSEMENT_COMPLETED</c> and <c>DISBURSEMENT_DECLINED</c> webhook events. In the sandbox environment, any card number can be used for testing, including for Apple Pay and Google Pay destinations: Amount - Result; <c>500</c> - The disbursement completes successfully; <c>2000</c> - The disbursement is declined with the <c>insufficient_funds</c> reason; <c>3000</c> - The disbursement is declined with the <c>high_risk</c> reason;</summary>
    public Task<RevolutResponse<Disbursement>> CreateAsync(DisbursementCreation request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisbursementsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a disbursement. Retrieve the details of a disbursement. Provide the unique disbursement ID, and the corresponding disbursement information is returned.</summary>
    public Task<RevolutResponse<Disbursement>> GetAsync(string disbursementId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisbursementsApi.Get(disbursementId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a disbursement refund. Retrieve the details of a disbursement refund. Provide the unique disbursement refund ID, and the corresponding refund information is returned. Card schemes can reverse a completed disbursement, for example in case of fraud or a customer complaint. When that happens, the funds are returned to your merchant account and the reversal appears as a disbursement refund, announced with the <c>DISBURSEMENT_REFUND_COMPLETED</c> webhook event. The webhook event contains the ID you can use with this endpoint.</summary>
    public Task<RevolutResponse<DisbursementRefund>> GetRefundAsync(string disbursementRefundId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisbursementsApi.GetRefund(disbursementRefundId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Check card details. Check whether a card or a saved payment method can receive disbursements, before you send funds with the Create a disbursement endpoint. The response includes the country the card was issued in, its brand, and its disbursement capabilities: whether it can receive disbursements at all (<c>eligible</c>), and whether the funds arrive within minutes rather than days (<c>fast_funds</c>). This operation is available to merchants with the gambling merchant category code (MCC 7995) only. If you collect and pass raw card details, you must be PCI DSS compliant.</summary>
    public Task<RevolutResponse<CardDetails>> CheckCardDetailsAsync(CardDetailsRequest request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisbursementsApi.CheckCardDetails(request, _transport.Headers(requestOptions), cancellationToken));
}
