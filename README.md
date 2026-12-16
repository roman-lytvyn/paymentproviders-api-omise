# Omise API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fomise?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/omise/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fomise?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/omise/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fomise%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/omise/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Omise)](https://www.nuget.org/packages/PaymentProviders.Api.Omise)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Omise)](https://www.nuget.org/packages/PaymentProviders.Api.Omise)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/omise/-/blob/main/LICENSE)

A typed client for the [Omise API](https://docs.omise.co/api-overview): charges, refunds, tokens, customers, sources,
transfers, disputes, schedules, links and more.

- **Requests authenticated.** The client sends your secret key with every call, and your public key to the vault for tokens.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Omise's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Omise
```

## Quick start

1. Sign in to the [Omise dashboard](https://dashboard.omise.co/) and switch to Test mode.
2. Open [Keys](https://dashboard.omise.co/test/keys). The page shows the public key (`pkey_...`) and the secret key
   (`skey_...`).
3. Create a charge from a card token (your page creates the token with Omise.js or the public key):

```csharp
using PaymentProviders.Api.Omise;
using PaymentProviders.Api.Omise.Models;

var omise = OmiseApiClient.Create(secretKey, publicKey);

var charge = await omise.Charges.CreateAsync(new ChargesCreateRequest
{
    Amount = 100000,
    Currency = "thb",
    Card = tokenId,
    RefId = "order-0001"
});

if (charge.IsSuccess)
    Console.WriteLine(charge.Value!.Status + " " + charge.Value.AuthorizeUri);
```

Create the client once and share it. The public key is only needed for tokens.

## Common tasks

### Create a card token

Tokens are created on the Omise vault with the public key. In a real shop the card details should go from the customer's
browser straight to Omise; use this call only where your PCI scope allows it:

```csharp
var token = await omise.Tokens.CreateAsync(new TokensCreateRequest
{
    Card = new TokensCreateRequestCard
    {
        Name = "Jane Doe",
        Number = "4242424242424242",
        ExpirationMonth = 12,
        ExpirationYear = 2030,
        SecurityCode = "123"
    }
});
```

### Look up a charge

```csharp
var found = await omise.Charges.GetAsync("chrg_test_0001");

if (found.IsSuccess)
    Console.WriteLine(found.Value!.Status);
```

### Capture or reverse a charge

```csharp
var captured = await omise.Charges.CaptureAsync("chrg_test_0001");
var reversed = await omise.Charges.ReverseAsync("chrg_test_0002");
```

### Refund a charge

```csharp
var refund = await omise.Refunds.CreateAsync("chrg_test_0001", new RefundsCreateRequest
{
    Amount = 50000,
    RefId = "refund-0001"
});
```

### Create a customer

```csharp
var customer = await omise.Customers.CreateAsync(new CustomersCreateRequest
{
    Email = "jane.doe@example.com",
    Description = "Jane Doe"
});
```

### Create a payment source

```csharp
var source = await omise.Sources.CreateAsync(new SourcesCreateRequest
{
    Amount = 100000,
    Currency = "thb",
    Type = "promptpay"
});
```

### Check the balance

```csharp
var balance = await omise.Balance.GetAsync();
```

## Handling responses

Calls return `OmiseResponse<T>`; calls that answer without a body return `OmiseResponse`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Omise accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Omise reported (`Code`, `Message`, `Location` and `Text`), `null` when the call succeeded |

```csharp
var response = await omise.Charges.GetAsync("chrg_test_0001");

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error}");
```

Omise answers HTTP 429 when you send too many requests; this is reported like any other error.

A call that is answered with something other than an error document, or whose body cannot be read, is reported the same
way: `Error.Text` holds the text of the answer.

## Repeating a call safely

Creating a charge or a refund accepts a `RefId`, your own reference. Omise uses it to stop a retried request from
creating a second object, and each `RefId` can be used only once per account:

```csharp
var charge = await omise.Charges.CreateAsync(new ChargesCreateRequest
{
    Amount = 100000,
    Currency = "thb",
    Customer = customerId,
    RefId = "order-0001"
});
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await omise.Charges.GetAsync("chrg_test_0001", cancellationToken: timeout.Token);
```

The API version is a setting; the client sends it as `Omise-Version`, and a single call can override it with
`OmiseRequestOptions.ApiVersion`. The request timeout is a setting too. The second argument of the constructor takes a
logger and the third takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new OmiseApiClient(new OmiseApiSettings
{
    SecretKey = secretKey,
    PublicKey = publicKey,
    ApiVersion = "2019-05-29",
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Omise posts an event to the endpoint set in the dashboard. The `Omise-Signature` header holds the hex HMAC-SHA256 of
the `Omise-Signature-Timestamp` header, a dot and the raw body, made with your webhook secret. During a secret rotation
the header carries two signatures and the verifier accepts either. Answer with a 2xx status. Check the signature before
you trust the body. `Key` of the event is one of `OmiseEventKeys`:

```csharp
using PaymentProviders.Api.Omise.Webhooks;

var verifier = new OmiseWebhookVerifier(webhookSecret);

app.MapPost("/omise/events", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    var signature = request.Headers["Omise-Signature"].ToString();
    var timestamp = request.Headers["Omise-Signature-Timestamp"].ToString();

    if (!verifier.Verify(body, signature, timestamp, TimeSpan.FromMinutes(5)))
        return Results.Unauthorized();

    var evt = OmiseWebhookReader.Parse(body);
    if (evt.Key == OmiseEventKeys.ChargeComplete && evt.Data?.Status == OmiseChargeStatuses.Successful)
    {
        // mark the charge evt.Data.Id as paid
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
var omise = new OmiseApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your keys and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Omise account:

```
dotnet test PaymentProviders.Api.Omise.UnitTests
```

The integration tests call the Omise API in test mode with the keys of a test account. Provide the secret key through the
`OMISE_SECRET_KEY` environment variable and optionally the public key through `OMISE_PUBLIC_KEY` (or a JSON file with
`secretKey` and `publicKey` members, named by `OMISE_KEY_FILE`), then run:

```
dotnet test PaymentProviders.Api.Omise.IntegrationTests
```

Without a secret key these tests are skipped. The webhook endpoint is a setting of the account, so the webhook tests need
it to point to a channel of the webhook inbox: set `WEBHOOK_INBOX_URL`, `WEBHOOK_INBOX_TOKEN` and `OMISE_WEBHOOK_CHANNEL`,
and `OMISE_WEBHOOK_SECRET` to also check the signature of every delivery.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful, as
refused by Omise with the reason listed in `SandboxLimits.cs`, or as pending. The pipeline fails on an endpoint with
neither a successful call nor a reason. Real deliveries through the inbox are received and read for 26 event keys (charge, refund, customer, card, dispute, recipient, transfer and schedule events); the account must have the webhook endpoint set to the channel and, to check signatures, `OMISE_WEBHOOK_SECRET` set to its webhook secret. Without a webhook secret Omise sends no signature headers, so the signature check is then exercised on payloads built from real events. The events tests also work without an inbox: they trigger real
events in test mode, read them back from the events API and run them through the webhook reader and the signature check.
Event keys test mode cannot raise are listed with their reason in `WebhookLimits.cs`.

## License

[MIT](LICENSE)
