using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Revolut.Models;
using PaymentProviders.Api.Revolut.Transport;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class SubscriptionPlansService
{
    private readonly RevolutTransport _transport;

    internal SubscriptionPlansService(RevolutTransport transport) => _transport = transport;

    /// <summary>Retrieve a subscription plan list. Retrieve all subscription plans configured for your merchant account. You can use the query parameters for: Filtering - Pagination; Filter the subscription plans that you want to retrieve, for example, only retrieve plans created within a specific date range. Parameters used for filtering: <c>from</c> <c>to</c> - View the subscription plans without loading all of them at once, for example, return a specified number of plans per page. Parameters used for pagination: <c>limit</c> <c>page_token</c> ;</summary>
    public Task<RevolutResponse<SubscriptionPlans>> ListAsync(SubscriptionPlansListOptions? options = null, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionPlansApi.List(RevolutQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create a subscription plan. Create a new subscription plan with one or more pricing variations. A subscription plan defines the billing structure for subscriptions. Each plan can have multiple variations (e.g., monthly vs. yearly), and each variation can have multiple billing phases (e.g., trial period followed by regular billing). These plans are designed for flexibility, allowing you to combine fixed recurring fees with unit-based or usage-based charges into a single, unified subscription. How subscription plans work A subscription plan consists of four hierarchical levels: 1. Plan: The top-level container (e.g., "Standard Plan") 1. Variations: Different pricing options (e.g., monthly vs. yearly) 1. Phases: Sequential billing stages within each variation 1. Subscription items: Individual line items within a phase that define how to charge (e.g., a base fee plus per-unit charges) Phases and billing items If a <c>trial_duration</c> is defined at the variation level, billing phases begin immediately after the trial ends. Phases execute in sequence based on their <c>ordinal</c> value (1, 2, 3, etc.): Concept - Behaviour; Cycle control - Each phase has a <c>cycle_duration</c> (e.g., <c>P1M</c> for monthly). Use <c>cycle_count</c> to limit how many cycles occur; if <c>null</c> or omitted, the phase runs indefinitely; Sequential transition - When a phase completes its cycles, the subscription advances to the next <c>ordinal</c>. If no next phase exists, the subscription stops automatically; Item composition - Each phase contains one or more <c>subscription_items</c> defining how charges are calculated: flat items apply a fixed cost multiplied by <c>quantity</c>; usage items are metered at the end of the cycle based on reported consumption; A plan combining a base platform fee and monthly user licenses: Variation: <c>Monthly Team</c> Phase 1 — <c>ordinal: 1</c>, <c>cycle_duration: P1M</c> Item - Type - <c>amount</c> - <c>quantity</c>; Base platform fee - <c>flat</c> - <c>4900</c> (£49.00) - <c>1</c>; User licenses - <c>flat</c> - <c>1000</c> (£10.00 per unit) - <c>5</c>; The customer is billed a fixed platform fee plus £10.00 for each of their 5 active licenses every month.</summary>
    public Task<RevolutResponse<SubscriptionPlan>> CreateAsync(SubscriptionPlanCreation request, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionPlansApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a subscription plan. Retrieve a specific subscription plan by its unique identifier. A subscription plan contains variations (different pricing options like monthly vs. yearly), and each variation contains phases (sequential billing stages). Phases execute based on their <c>ordinal</c> value. When a phase completes its <c>cycle_count</c>, the subscription moves to the next phase. If <c>cycle_count</c> is <c>null</c> or omitted, the phase continues indefinitely. If a <c>trial_duration</c> is defined, phases begin immediately after the trial ends.</summary>
    public Task<RevolutResponse<SubscriptionPlan>> GetAsync(string subscriptionPlanId, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionPlansApi.Get(subscriptionPlanId, _transport.Headers(requestOptions), cancellationToken));
}
