# Revolut Merchant API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Frevolut?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/revolut/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Frevolut?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/revolut/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Frevolut%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/revolut/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Revolut)](https://www.nuget.org/packages/PaymentProviders.Api.Revolut)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Revolut)](https://www.nuget.org/packages/PaymentProviders.Api.Revolut)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/revolut/-/blob/main/LICENSE)

A typed client for the [Revolut Merchant API](https://developer.revolut.com/docs/merchant/merchant-api): orders,
holds and refunds, saved payment methods, subscriptions, disputes, payouts, disbursements, reports and webhooks.

- **One key.** Give it the secret API key and call the API.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Revolut's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Revolut
```

## Quick start

1. Sign in to [Revolut Business](https://business.revolut.com/) and open Merchant > APIs (the sandbox merchant account
   is separate: [sandbox](https://sandbox-business.revolut.com/)).
2. Copy the secret key of the Merchant API. See the
   [Merchant API docs](https://developer.revolut.com/docs/merchant/merchant-api).
3. Create an order:

```csharp
using PaymentProviders.Api.Revolut;
using PaymentProviders.Api.Revolut.Models;

var revolut = RevolutApiClient.Create(secretKey); // sandbox

var order = await revolut.Orders.CreateAsync(new OrderCreationV8
{
    Amount = 4200, // in minor units: 42.00 GBP
    Currency = "GBP"
});

if (order.IsSuccess)
    Console.WriteLine($"Send the buyer to {order.Value!.CheckoutUrl}");
```

The sandbox is the default. For real payments pass the environment:
`RevolutApiClient.Create(secretKey, RevolutEnvironment.Live)`.

## Common tasks

### Check whether an order is paid

```csharp
var order = await revolut.Orders.GetAsync(orderId);

if (order.Value?.State == OrderState.Completed)
    Console.WriteLine("Paid");
```

Known values such as `OrderState.Completed` come as constants. The properties stay strings, so a value Revolut adds
later still reaches you.

### Hold the money and take it later

```csharp
var order = await revolut.Orders.CreateAsync(new OrderCreationV8
{
    Amount = 4200,
    Currency = "GBP",
    CaptureMode = CaptureModeV2.Manual
});

// after the buyer paid
await revolut.Orders.CaptureAsync(order.Value!.Id!, new OrderCaptureV2 { Amount = 4200 });
```

### Refund a payment

```csharp
var refund = await revolut.Orders.RefundAsync(orderId,
    new OrderRefundV2 { Amount = 500, Currency = "GBP" },
    new RevolutRequestOptions { IdempotencyKey = $"refund-{orderNumber}" });
```

### Charge a saved payment method

```csharp
var methods = await revolut.Customers.ListPaymentMethodsAsync(customerId);

await revolut.Orders.PayAsync(orderId, new SavedPaymentMethod
{
    SavedPaymentMethodValue = new SavedPaymentMethodSavedPaymentMethod
    {
        Type = SavedPaymentMethodSavedPaymentMethodType.Card,
        Id = paymentMethodId,
        Initiator = SavedPaymentMethodSavedPaymentMethodInitiator.Merchant
    }
});
```

### Start a subscription

```csharp
var subscription = await revolut.Subscriptions.CreateAsync(new SubscriptionCreation
{
    PlanVariationId = planVariationId,
    CustomerId = customerId
});
```

### Challenge a dispute

```csharp
using var receipt = File.OpenRead("receipt.pdf");

var evidence = await revolut.Disputes.UploadEvidenceAsync(disputeId, new RevolutFile(receipt, "receipt.pdf"));
```

Pass the identifier of the uploaded evidence to `Disputes.ChallengeAsync`. Revolut offers disputes in the live
environment only.

## Handling responses

Calls return `RevolutResponse<T>`, or `RevolutResponse` when Revolut sends nothing back.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Revolut accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the result, `null` when the call failed |
| `Error` | what Revolut reported, `null` when the call succeeded |

```csharp
var response = await revolut.Orders.GetAsync(orderId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error?.Code} {response.Error?.Message}");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var order = await revolut.Orders.GetAsync(orderId, cancellationToken: timeout.Token);
```

The request timeout and the API version are settings. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var revolut = new RevolutApiClient(new RevolutApiSettings
{
    SecretKey = secretKey,
    Environment = RevolutEnvironment.Live,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

The client does not sign requests. If request signing is turned on for your live key, add the `Revolut-Api-Signature`
and `Revolut-Api-Timestamp` headers in your own handler and pass it the same way.

## Webhooks

Create a webhook with `Webhooks.CreateAsync`, keep its signing secret and check the signature on the **raw** request
body before trusting a notification:

```csharp
using PaymentProviders.Api.Revolut.Webhooks;

var verifier = new RevolutWebhookVerifier(signingSecret);

app.MapPost("/revolut/events", async (HttpRequest request) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!verifier.Verify(request.Headers["Revolut-Signature"], request.Headers["Revolut-Request-Timestamp"], body))
        return Results.BadRequest();

    var notification = RevolutWebhookVerifier.Parse(body);

    if (notification.Event == WebhookEvents.OrderCompleted)
    {
        // handle notification.OrderId
    }

    return Results.Ok();
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var revolut = new RevolutApiClient(new RevolutApiSettings { SecretKey = secretKey }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your secret key, card data and personal data. Do not write them to logs as they
> are.

## Running the tests

The unit tests need no Revolut account:

```
dotnet test PaymentProviders.Api.Revolut.UnitTests
```

The integration tests call the Revolut sandbox with its secret API key. Provide it through the REVOLUT_API_KEY
environment variable (or a JSON file with an apiKey member, named by REVOLUT_KEY_FILE) and run:

```
dotnet test PaymentProviders.Api.Revolut.IntegrationTests
```

Without a key these tests are skipped. The webhook test additionally needs WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN: it
registers a webhook that points at a public inbox, cancels an order, waits for the real delivery and checks its
signature.

Every endpoint of the client is called, or listed with the reason in SandboxLimits.cs; the run writes
`endpoints.txt`, which feeds the endpoints badge above. Webhook event types that a test cannot trigger are listed with their reason in
WebhookLimits.cs.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because a Revolut sandbox requires identity and residence verification in a country where Revolut operates, which could not be completed. Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](https://git.lytvyn.org/payments/api/revolut/-/blob/main/LICENSE)
