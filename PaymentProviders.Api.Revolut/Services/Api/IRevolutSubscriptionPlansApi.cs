using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutSubscriptionPlansApi
{
    [Get("/api/subscription-plans")]
    Task<ApiResponse<SubscriptionPlans>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscription-plans")]
    Task<ApiResponse<SubscriptionPlan>> Create([Body] SubscriptionPlanCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/subscription-plans/{subscriptionPlanId}")]
    Task<ApiResponse<SubscriptionPlan>> Get(string subscriptionPlanId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
