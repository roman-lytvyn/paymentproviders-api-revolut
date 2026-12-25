using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class DisputesService
{
    private readonly RevolutTransport _transport;

    internal DisputesService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a dispute list. Retrieve a list of disputes associated with your merchant account. This endpoint is only available in Production environment. You can also use the query parameters for: Filtering - Pagination; Filter the diputes that you want to retrieve, for example, only retrieve the disputes that have a specific state. Parameters used for filtering: <c>from_created_date</c> <c>to_created_date</c> <c>payment_id</c> <c>state</c> - View the disputes without loading all of them at once, for example, return a specified number of disputes per page. Parameters used for pagination: <c>limit</c> <c>from_created_date</c> or <c>to_created_date</c> ;</summary>
    public Task<RevolutResponse<List<Dispute>>> ListAsync(DisputesListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a dispute. Retrieve the details of a specific dispute by its ID. This endpoint is only available in Production environment.</summary>
    public Task<RevolutResponse<Dispute>> GetAsync(string disputeId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Accept a dispute. Marks a specific dispute as accepted. After accepting a dispute, you cannot challenge it. This endpoint is only available in Production environment.</summary>
    public Task<RevolutResponse> AcceptAsync(string disputeId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DisputesApi.Accept(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Challenge a dispute. Allows challenging a dispute with a reason, comment and associated evidences. Use the uploaded evidences to provide proof for the challenge. A dispute previously accepted, cannot be challenged. This endpoint is only available in Production environment.</summary>
    public Task<RevolutResponse> ChallengeAsync(string disputeId, DisputeChallenge request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.DisputesApi.Challenge(disputeId, request, _transport.Headers(requestOptions), cancellationToken));
}
