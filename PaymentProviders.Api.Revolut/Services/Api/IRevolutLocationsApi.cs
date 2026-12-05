using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutLocationsApi
{
    [Get("/api/locations")]
    Task<ApiResponse<List<Location>>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/locations")]
    Task<ApiResponse<Location>> Create([Body] LocationCreation? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/locations/{locationId}")]
    Task<ApiResponse<Location>> Get(string locationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/locations/{locationId}")]
    Task<ApiResponse<Location>> Update(string locationId, [Body] LocationUpdate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/locations/{locationId}")]
    Task<ApiResponse<string>> Delete(string locationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
