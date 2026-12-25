using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutDisputesApi
{
    [Get("/api/disputes")]
    Task<ApiResponse<List<Dispute>>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/disputes/{disputeId}")]
    Task<ApiResponse<Dispute>> Get(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/disputes/{disputeId}/accept")]
    Task<ApiResponse<string>> Accept(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/disputes/{disputeId}/challenge")]
    Task<ApiResponse<string>> Challenge(string disputeId, [Body] DisputeChallenge request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
