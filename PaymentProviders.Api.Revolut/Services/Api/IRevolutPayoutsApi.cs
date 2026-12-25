using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutPayoutsApi
{
    [Get("/api/payouts")]
    Task<ApiResponse<List<PayoutV2>>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/payouts")]
    Task<ApiResponse<PayoutV2>> Create([Body] PayoutCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/payouts/{payoutId}")]
    Task<ApiResponse<PayoutV2>> Get(string payoutId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
