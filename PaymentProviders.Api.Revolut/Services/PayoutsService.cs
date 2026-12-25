using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class PayoutsService
{
    private readonly RevolutTransport _transport;

    internal PayoutsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a payout list. Retrieve payouts from your Merchant account. You can also use the query parameters for: Filtering - Pagination; Filter the payouts that you want to retrieve, for example, only retrieve the payouts with a specific currency or state. Parameters used for filtering: <c>from_created_date</c> <c>to_created_date</c> <c>currency</c> <c>state</c> - Control the number of payouts returned per page. Parameters used for pagination: <c>limit</c> ;</summary>
    public Task<RevolutResponse<List<PayoutV2>>> ListAsync(PayoutsListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a payout. Create an internal payout from your Merchant account to a business account. Payout amount cannot be specified: the full available balance from your merchant account for the specified <c>source_currency</c> is paid out to the destination account. The payout amount is calculated during processing, which is why the <c>amount</c> and <c>currency</c> fields are absent from the response while the payout is in the <c>processing</c> state. Use the Retrieve a payout endpoint to track its status.</summary>
    public Task<RevolutResponse<PayoutV2>> CreateAsync(PayoutCreation request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a payout. Retrieve the details of a payout. Provide the unique payout ID, and the corresponding payout information is returned.</summary>
    public Task<RevolutResponse<PayoutV2>> GetAsync(string payoutId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(payoutId, _transport.Headers(requestOptions), cancellationToken));
}
