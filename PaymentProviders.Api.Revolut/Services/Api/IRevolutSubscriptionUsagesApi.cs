using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using Refit;

namespace PaymentProviders.Api.Revolut.Services.Api;

internal interface IRevolutSubscriptionUsagesApi
{
    [Get("/api/subscription-usages")]
    Task<ApiResponse<SubscriptionUsages>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/subscription-usages")]
    Task<ApiResponse<SubscriptionUsage>> Create([Body] SubscriptionUsageCreation request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/subscription-usages/{usageId}")]
    Task<ApiResponse<SubscriptionUsage>> Get(string usageId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/api/subscription-usages/{usageId}")]
    Task<ApiResponse<SubscriptionUsage>> Update(string usageId, [Body] SubscriptionUsageUpdate request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/api/subscription-usages/{usageId}")]
    Task<ApiResponse<string>> Delete(string usageId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
