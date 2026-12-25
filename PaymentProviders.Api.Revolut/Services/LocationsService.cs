using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class LocationsService
{
    private readonly RevolutTransport _transport;

    internal LocationsService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve location list. Retrieve a list of locations registered for the merchant. Without the <c>type</c> query parameter, this endpoint returns only online locations by default. To retrieve physical locations, you must explicitly specify <c>type=physical</c> in the query parameters.</summary>
    public Task<RevolutResponse<List<Location>>> ListAsync(LocationsListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a location. Create a <c>Location</c> object. Supports <c>online</c> and <c>physical</c> location types. Location names, addresses, and geolocations must be unique across all locations. If the request duplicates an existing location, the API returns a <c>400</c> error with one of the following error codes: <c>duplicated_location_name</c>, <c>duplicated_location_address</c>, or <c>duplicated_location_geolocation</c> (physical locations). If two identical requests are processed concurrently, one of them creates the location, and the other returns <c>201</c> with the already-created location.</summary>
    public Task<RevolutResponse<Location>> CreateAsync(LocationCreation? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a location. Retrieve details of a specific location, based on its ID.</summary>
    public Task<RevolutResponse<Location>> GetAsync(string locationId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Get(locationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a location. Update details of a specific location, based on its ID. Only the fields provided in the request will be updated. Any omitted fields will retain their current values. The value of the location's <c>type</c> parameter cannot be updated. If the <c>type</c> in the request body doesn't match the location's current <c>type</c>, the request fails. When updating a physical location, always specify <c>"type": "physical"</c> in the request body. If the <c>type</c> parameter is omitted, the request is processed as an online location update, and the physical <c>details</c> fields in the request body are silently ignored.</summary>
    public Task<RevolutResponse<Location>> UpdateAsync(string locationId, LocationUpdate? request = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LocationsApi.Update(locationId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a location. Delete a specific location, based on its ID.</summary>
    public Task<RevolutResponse> DeleteAsync(string locationId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.LocationsApi.Delete(locationId, _transport.Headers(requestOptions), cancellationToken));
}
