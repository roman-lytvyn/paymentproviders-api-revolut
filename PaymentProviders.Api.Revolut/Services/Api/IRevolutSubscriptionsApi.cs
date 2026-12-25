using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutSubscriptionsApi
{
    [Get("/api/subscriptions")]
    Task<ApiResponse<Subscriptions>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscriptions")]
    Task<ApiResponse<Subscription>> Create([Body] SubscriptionCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/subscriptions/{subscriptionId}")]
    Task<ApiResponse<Subscription>> Get(string subscriptionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/subscriptions/{subscriptionId}")]
    Task<ApiResponse<Subscription>> Update(string subscriptionId, [Body] SubscriptionUpdate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscriptions/{subscriptionId}/change-plan")]
    Task<ApiResponse<string>> ChangePlan(string subscriptionId, [Body] SubscriptionChangePlan request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscriptions/{subscriptionId}/change-renewal-date")]
    Task<ApiResponse<string>> ChangeRenewalDate(string subscriptionId, [Body] SubscriptionUpdateRenewalDate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscriptions/{subscriptionId}/cancel")]
    Task<ApiResponse<string>> Cancel(string subscriptionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/subscriptions/{subscriptionId}/cycles")]
    Task<ApiResponse<SubscriptionCycles>> ListCycles(string subscriptionId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/subscriptions/{subscriptionId}/cycles/{cycleId}")]
    Task<ApiResponse<SubscriptionCycle>> GetCycle(string subscriptionId, string cycleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
