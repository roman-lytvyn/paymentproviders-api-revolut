using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class SubscriptionUsagesService
{
    private readonly RevolutTransport _transport;

    internal SubscriptionUsagesService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a subscription usage list. Retrieve all usage records for the merchant account. Results are ordered by <c>usage_date</c>, unlike other list endpoints which order by <c>created_at</c>. You can use the query parameters for: Filtering - Pagination; Filter the usage records that you want to retrieve, for example, only retrieve records for a specific subscription or billing cycle. Parameters used for filtering: <c>subscription_id</c> <c>subscription_cycle_id</c> <c>from_usage_date</c> <c>to_usage_date</c> - View usage records without loading all of them at once, for example, return a specified number of records per page. Parameters used for pagination: <c>limit</c> <c>page_token</c> ;</summary>
    public Task<RevolutResponse<SubscriptionUsages>> ListAsync(SubscriptionUsagesListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionUsagesApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a subscription usage. Report a unit of consumption against a usage-based subscription item. Revolut accumulates reported records throughout the billing cycle and processes the charge after the cycle's <c>usage_cutoff_date</c>. Resolve the billing cycle Revolut automatically identifies the applicable billing cycle from the <c>usage_date</c> you provide. The following submission windows are accepted: Window - Rule; Active cycle - <c>usage_date</c> falls within the current cycle (<c>start_date ≤ usage_date &lt; end_date</c>); Past cycle correction - <c>usage_date</c> falls within a recently ended cycle, and the request is made before that cycle's <c>usage_cutoff_date</c> (12 hours after <c>end_date</c> by default); Next upcoming cycle - <c>usage_date</c> falls within the one next future cycle. Revolut creates a <c>pending</c> cycle to hold the record until it becomes active; Any <c>usage_date</c> outside these windows causes the request to be rejected. How Revolut calculates the charge After the <c>usage_cutoff_date</c> passes, all records for each usage item are aggregated using the method defined on the subscription plan: Method - Behaviour; <c>sum</c> - Totals all reported values during the cycle. Use for cumulative metrics (e.g., total GB transferred); <c>latest</c> - Uses the most recently reported value at the <c>usage_cutoff_date</c>. If no usages are reported during the cycle, the charge is 0. Use for gauge-style metrics (e.g., active seat count at month-end); <c>max</c> - Uses the highest value reported during the cycle. Use for capacity-based billing (e.g., peak concurrent connections); The aggregated total is multiplied by the unit price to produce the final charge. The <c>Idempotency-Key</c> header is required for this endpoint. Providing a unique idempotency key ensures that duplicate requests due to retries or network issues do not result in duplicate usage records.</summary>
    public Task<RevolutResponse<SubscriptionUsage>> CreateAsync(SubscriptionUsageCreation request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionUsagesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a subscription usage. Retrieve a usage record by its unique identifier. Use this endpoint to get the details of a specific usage that was reported or updated.</summary>
    public Task<RevolutResponse<SubscriptionUsage>> GetAsync(string usageId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionUsagesApi.Get(usageId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update a subscription usage. Update the quantity or metadata of a subscription usage record.</summary>
    public Task<RevolutResponse<SubscriptionUsage>> UpdateAsync(string usageId, SubscriptionUsageUpdate request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionUsagesApi.Update(usageId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a subscription usage. Delete a subscription usage record. This operation is only permitted while the billing cycle is still open.</summary>
    public Task<RevolutResponse> DeleteAsync(string usageId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SubscriptionUsagesApi.Delete(usageId, _transport.Headers(requestOptions), cancellationToken));
}
