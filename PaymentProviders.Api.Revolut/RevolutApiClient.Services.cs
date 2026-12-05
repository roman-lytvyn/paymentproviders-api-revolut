using PaymentProviders.Api.Revolut.Services;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut;

public sealed partial class RevolutApiClient
{
    public OrdersService Orders { get; private set; } = null!;

    public CustomersService Customers { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public PaymentsService Payments { get; private set; } = null!;

    public SubscriptionPlansService SubscriptionPlans { get; private set; } = null!;

    public SubscriptionsService Subscriptions { get; private set; } = null!;

    public SubscriptionUsagesService SubscriptionUsages { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public DisbursementsService Disbursements { get; private set; } = null!;

    public ReportRunsService ReportRuns { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    public ApplePayDomainsService ApplePayDomains { get; private set; } = null!;

    public SynchronousWebhooksService SynchronousWebhooks { get; private set; } = null!;

    public LocationsService Locations { get; private set; } = null!;

    public TerminalsService Terminals { get; private set; } = null!;

    public PaymentIntentsService PaymentIntents { get; private set; } = null!;

    private void CreateServices(RevolutTransport transport)
    {
        Orders = new OrdersService(transport);
        Customers = new CustomersService(transport);
        Disputes = new DisputesService(transport);
        Payments = new PaymentsService(transport);
        SubscriptionPlans = new SubscriptionPlansService(transport);
        Subscriptions = new SubscriptionsService(transport);
        SubscriptionUsages = new SubscriptionUsagesService(transport);
        Payouts = new PayoutsService(transport);
        Disbursements = new DisbursementsService(transport);
        ReportRuns = new ReportRunsService(transport);
        Webhooks = new WebhooksService(transport);
        ApplePayDomains = new ApplePayDomainsService(transport);
        SynchronousWebhooks = new SynchronousWebhooksService(transport);
        Locations = new LocationsService(transport);
        Terminals = new TerminalsService(transport);
        PaymentIntents = new PaymentIntentsService(transport);
    }
}
