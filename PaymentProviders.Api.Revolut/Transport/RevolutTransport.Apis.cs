using System;
using System.Net.Http;
using PaymentProviders.Api.Revolut.Services.Api;
using Refit;

namespace PaymentProviders.Api.Revolut.Transport;

internal sealed partial class RevolutTransport
{
    internal IRevolutOrdersApi OrdersApi { get; private set; } = null!;
    internal IRevolutCustomersApi CustomersApi { get; private set; } = null!;
    internal IRevolutDisputesApi DisputesApi { get; private set; } = null!;
    internal IRevolutPaymentsApi PaymentsApi { get; private set; } = null!;
    internal IRevolutSubscriptionPlansApi SubscriptionPlansApi { get; private set; } = null!;
    internal IRevolutSubscriptionsApi SubscriptionsApi { get; private set; } = null!;
    internal IRevolutSubscriptionUsagesApi SubscriptionUsagesApi { get; private set; } = null!;
    internal IRevolutPayoutsApi PayoutsApi { get; private set; } = null!;
    internal IRevolutDisbursementsApi DisbursementsApi { get; private set; } = null!;
    internal IRevolutReportRunsApi ReportRunsApi { get; private set; } = null!;
    internal IRevolutWebhooksApi WebhooksApi { get; private set; } = null!;
    internal IRevolutApplePayDomainsApi ApplePayDomainsApi { get; private set; } = null!;
    internal IRevolutSynchronousWebhooksApi SynchronousWebhooksApi { get; private set; } = null!;
    internal IRevolutLocationsApi LocationsApi { get; private set; } = null!;
    internal IRevolutTerminalsApi TerminalsApi { get; private set; } = null!;
    internal IRevolutPaymentIntentsApi PaymentIntentsApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        OrdersApi = RestService.For<IRevolutOrdersApi>(client("default"), refitSettings);
        CustomersApi = RestService.For<IRevolutCustomersApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<IRevolutDisputesApi>(client("default"), refitSettings);
        PaymentsApi = RestService.For<IRevolutPaymentsApi>(client("default"), refitSettings);
        SubscriptionPlansApi = RestService.For<IRevolutSubscriptionPlansApi>(client("default"), refitSettings);
        SubscriptionsApi = RestService.For<IRevolutSubscriptionsApi>(client("default"), refitSettings);
        SubscriptionUsagesApi = RestService.For<IRevolutSubscriptionUsagesApi>(client("default"), refitSettings);
        PayoutsApi = RestService.For<IRevolutPayoutsApi>(client("default"), refitSettings);
        DisbursementsApi = RestService.For<IRevolutDisbursementsApi>(client("default"), refitSettings);
        ReportRunsApi = RestService.For<IRevolutReportRunsApi>(client("default"), refitSettings);
        WebhooksApi = RestService.For<IRevolutWebhooksApi>(client("default"), refitSettings);
        ApplePayDomainsApi = RestService.For<IRevolutApplePayDomainsApi>(client("default"), refitSettings);
        SynchronousWebhooksApi = RestService.For<IRevolutSynchronousWebhooksApi>(client("default"), refitSettings);
        LocationsApi = RestService.For<IRevolutLocationsApi>(client("default"), refitSettings);
        TerminalsApi = RestService.For<IRevolutTerminalsApi>(client("default"), refitSettings);
        PaymentIntentsApi = RestService.For<IRevolutPaymentIntentsApi>(client("default"), refitSettings);
    }
}
