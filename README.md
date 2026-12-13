# ElBruno.AI.Decisions

![ElBruno.AI.Decisions: Less chat. More decisions. Foundry, Ollama and Jev.](images/decisions-header.png)

[![CI](https://github.com/elbruno/ElBruno.AI.Decisions/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/elbruno/ElBruno.AI.Decisions/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ElBruno.AI.Decisions)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ElBruno.AI.Decisions)
[![.NET 10 and 11](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/download/dotnet)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/elbruno/ElBruno.AI.Decisions?style=social)](https://github.com/elbruno/ElBruno.AI.Decisions)
[![Twitter Follow](https://img.shields.io/twitter/follow/elbruno?style=social)](https://twitter.com/elbruno)

One .NET API for **classification, routing, rubric scoring, and proposition
assessment**, with probability distributions instead of generated text.
Start with Microsoft-Decision-1 on **Foundry**, run models locally with
**Foundry Local**, **Llama App**, or **Ollama**, or use the native **Jev** SDK.

Read the [introduction and quickstarts](docs/blog/introducing-elbruno-ai-decisions.md).

The experimental [Microsoft.Extensions.AI decision adapter](docs/microsoft-extensions-ai.md#microsoftextensionsai-idecisionclient-experimental)
supports typed decision definitions and middleware for the provider-neutral API.

| Package | NuGet | Downloads | Role |
| --- | --- | --- | --- |
| `ElBruno.AI.Decisions` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions) | `IDecisionClient`, Choice/Score/Assessment results, Microsoft.Extensions.AI routing |
| `ElBruno.AI.Decisions.Foundry` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.Foundry.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Foundry) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.Foundry.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Foundry) | Microsoft-Decision-1/SystemOne and gpt-6-luna/Azure OpenAI Decisions |
| `ElBruno.AI.Decisions.Foundry.Local` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.Foundry.Local.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Foundry.Local) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.Foundry.Local.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Foundry.Local) | Cached typed-decision models through the Foundry Local SDK |
| `ElBruno.AI.Decisions.Ollama` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.Ollama.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Ollama) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.Ollama.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Ollama) | Local System One decision models through `/v1/systemone` |
| `ElBruno.AI.Decisions.Llama` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.Llama.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Llama) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.Llama.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Llama) | Llama App text, image and audio decision models |
| `ElBruno.AI.Decisions.Jev` | [![NuGet](https://img.shields.io/nuget/v/ElBruno.AI.Decisions.Jev.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Jev) | [![Downloads](https://img.shields.io/nuget/dt/ElBruno.AI.Decisions.Jev.svg?style=flat-square)](https://www.nuget.org/packages/ElBruno.AI.Decisions.Jev) | Native TypeSafe AI Jev SDK and an `IDecisionClient` adapter |

**Compatibility:** all six packages target .NET 10 and .NET 11 starting
with `0.12.0`. The experimental Microsoft.Extensions.AI decision adapter
is available starting with `0.11.0`. See the NuGet links above for release
availability. Live Jev compatibility remains unverified.
See [release status and instructions](docs/releasing.md) for limitations.
The original `ElBruno.AI.Jev` package has **not yet been deprecated**.
**Ollama correction:** native System One support requires `0.6.1` or later.
The published `0.6.0` package used a chat-logprob approach; upgrade before using
the Ollama example below. The published `0.6.2` package passed a live
`nimble` smoke test on Ollama `0.35.1` on October 13, 2026.
See [validation scope and results](docs/testing.md#live-ollama-smoke-test).

## 1. Foundry: Microsoft-Decision-1

Reference package: `ElBruno.AI.Decisions.Foundry`. After `az login`, initialize
the client directly from a Foundry project endpoint, deployment name, and
explicit credential:

```csharp
using Azure.Identity;
using ElBruno.AI.Decisions.Foundry;

using var client = new FoundryDecisionClient(
    new Uri("https://<resource>.services.ai.azure.com/api/projects/<project>"),
    "<deployment-name>",
    new AzureCliCredential());

var teams = new Dictionary<string, string?>
{
    ["billing"] = "Invoices and payments",
    ["support"] = "Technical problems"
};
var result = await client.ChooseAsync(
    "Please correct my invoice.",
    "Which team should handle this request?",
    teams);

Console.WriteLine($"{result.Choice}: {result.Confidence:P1}");
```

**Illustrative response** (values vary by model and input):

```json
{
  "answers": {
    "decision": {
      "type": "choice",
      "choice": "billing",
      "probabilities": { "billing": 0.99, "support": 0.01 },
      "confidence": 0.95
    }
  }
}
```

Console output: `billing: 95.0%` (formatting follows your current culture).
The SDK exposes `Choice`, `Probabilities`, and the provider's `Confidence`;
confidence is not necessarily the selected label's probability.

Starting in 0.6.3, all three operations also expose optional `result.Usage` with
nullable input, output, total, reasoning and cached token counters. Missing
values stay null and reported zero stays zero. Totals are never inferred.
Availability depends on the provider/model; cross-model token counts do not
imply equivalent computation or cost. See [usage semantics](docs/decisions.md#provider-reported-token-usage).

**URL template:** `https://<resource>.services.ai.azure.com/providers/microsoft/v1/systemone`.
Both the resource root (`https://<resource>.services.ai.azure.com/`) and project
endpoint (`https://<resource>.services.ai.azure.com/api/projects/<project>`)
resolve to this resource-scoped route, with or without a trailing slash. Full
invocation URLs and custom paths are used unchanged. **Deployment name:** use
the name of your deployed model, for example `msft-decision-1`, not necessarily
the catalog model name `Microsoft-Decision-1`. The endpoint-first constructor
accepts any `Azure.Core.TokenCredential`, including `AzureCliCredential` for
local development and `ManagedIdentityCredential` in a hosted app. It uses the
credential you pass; it does not select or replace one.

### Advanced configuration and custom transports

Use `FoundryDecisionOptions` when configuring API keys, timeouts, or the Azure
OpenAI Decisions API. `AddFoundryDecisions` uses the same endpoint resolution:

```csharp
builder.Services.AddFoundryDecisions(options =>
{
    options.Endpoint = new Uri("https://<resource>.services.ai.azure.com/api/projects/<project>");
    options.Model = "<deployment-name>";
    options.Credential = new AzureCliCredential();
});
```

For custom HTTP handlers or transport settings, use the caller-managed
`HttpClient` overload. The client borrows the `HttpClient` and does not dispose
it; the caller must keep it alive while requests run and dispose it afterward.
The client sets `HttpClient.Timeout` to infinite and enforces
`FoundryDecisionOptions.Timeout` per request.

Choice, Score and Assess passed a live API-key smoke test on October 9, 2026,
and Azure CLI/Entra checks on October 26, 2026.
That does not prove calibration or production readiness.
See the [complete Foundry sample](samples/12-FoundryDecision/README.md),
[configuration and user secrets](docs/configuration.md#foundry-and-ollama-providers),
and [Microsoft's endpoint example](https://techcommunity.microsoft.com/blog/azure-ai-foundry-blog/introducing-microsoft-decision-1-in-microsoft-foundry-for-decision-and-classific/4562742).

### Azure OpenAI Decisions API: gpt-6-luna

Select the separate Azure OpenAI Decisions contract explicitly. Use your
deployment name for `Model`; the provider appends `/openai/v1/decisions` to a
resource root.

```csharp
using ElBruno.AI.Decisions.Foundry;

using var client = new FoundryDecisionClient(new FoundryDecisionOptions
{
    Api = FoundryDecisionApi.OpenAIDecisions,
    Endpoint = new Uri("https://<resource>.openai.azure.com"),
    Model = "<gpt-6-luna-deployment>"
});

var result = await client.ChooseAsync(
    "Please correct my invoice.",
    "Which team should handle this request?",
    new Dictionary<string, string?> { ["billing"] = "Invoices and payments", ["support"] = "Technical problems" });
```

`OpenAIDecisions` maps `AssessAsync` to a `predicate` question, `ChooseAsync`
to `choice`, and `ScoreAsync` to `score`. The existing default remains
`SystemOne` for Microsoft-Decision-1 deployments. See the
[Azure OpenAI Decisions documentation](https://learn.microsoft.com/en-us/azure/foundry/openai/how-to/decisions).

For image input or multiple questions per request, use the Foundry-specific
`DecideAsync` API. It accepts text or user messages containing `input_text` and
`input_image` parts, and returns typed answers correlated by question name,
including per-question refusals and token usage. See the [Foundry sample](samples/12-FoundryDecision/README.md)
for configuration and an offline-capable multi-question example.
The [step-by-step walkthrough](samples/12-FoundryDecision/README.md) configures
both deployments independently, runs batch/image examples, and enables the live
tests. The gpt-6-luna batch, token usage, and a synthetic image request passed
live Azure CLI/Entra checks on October 26, 2026. This does not establish model
accuracy or calibration.

## Foundry Local: local typed decisions

The separate `ElBruno.AI.Decisions.Foundry.Local` package adapts cached Foundry
Local models that advertise `noul`, `choice`, and `score` capabilities to the
shared `IDecisionClient`. When needed, it registers the existing cache directory
as a `typed-decision` model under a distinct local alias, without copying or
downloading model assets or shadowing the public CLI alias. Initialize
`FoundryLocalManager` with `AppName = "foundry"` to use the CLI's default cache,
then resolve a model with `FoundryLocalDecisionModelResolver`. `kev-0.8b` was
verified with real CPU inference; `kev-4b` is capability-supported but not
inference-verified. CLM exposes candidate-ranking capabilities and is not
treated as a decision model. See the [package guide](docs/nuget-foundry-local-readme.md)
and [local inference test](docs/testing.md#foundry-local-decision-smoke-test).

## Llama App: local multimodal decisions

The separate `ElBruno.AI.Decisions.Llama` provider supports shared text
decisions and native named batches with image and audio input. Start Llama App
with a locally installed decision model; no model is downloaded by the SDK.
Run `dotnet run --project samples/13-LlamaDecision` and optionally pass
`--model <id>`, `--endpoint <url>`, `--image <path>` or `--audio <path>`.
`--offline` uses synthetic responses. Install the
[Llama package](https://www.nuget.org/packages/ElBruno.AI.Decisions.Llama).
See the [package guide](docs/nuget-llama-readme.md) for privacy, limits and
score semantics. Audio input reached the tested model, but reliable speech
classification remains unverified. Model confidence does not establish accuracy;
see the [sample's audio findings](samples/13-LlamaDecision/README.md).

## 2. Ollama: local decisions

Reference package: `ElBruno.AI.Decisions.Ollama`.
Start **Ollama v0.35.0 or later** and pull a decision model: `ollama pull nimble`.
The same task runs locally:

```csharp
using ElBruno.AI.Decisions.Ollama;

using var client = new OllamaDecisionClient(new OllamaDecisionOptions
{
    Endpoint = new Uri("http://localhost:11434/"),
    Model = "nimble"
});

var teams = new Dictionary<string, string?>
{
    ["billing"] = "Invoices and payments",
    ["support"] = "Technical problems"
};
var result = await client.ChooseAsync(
    "Please correct my invoice.",
    "Which team should handle this request?",
    teams);

Console.WriteLine($"{result.Choice}: {result.Confidence:P1}");
```

**Illustrative response** (not a live test result):

```json
{
  "model": "nimble",
  "answers": {
    "decision": {
      "type": "choice",
      "choice": "billing",
      "probabilities": { "billing": 0.9, "support": 0.1 },
      "confidence": 0.531
    }
  },
  "usage": { "input_tokens": 174, "output_tokens": 1 }
}
```

Console output: `billing: 53.1%` (formatting follows your current culture).

**URL template:** `http://<ollama-host>:11434/v1/systemone`.
Resource roots append `/v1/systemone`; full invocation URLs are preserved.
**Model:** a locally installed System One decision model such as `nimble`,
Tev1, `clef`, or `clef-flash`, not a general-purpose chat or cloud model.
No API key is required locally. Choice limits depend on the model (typically
2-26 options; the API permits up to 255). The shared Score API supports 2-10
ordered levels. Text requests are limited to 64 KiB and are never truncated.

The client sends native `state` and named `questions` for Choice, Score, and
Noul, without chat prompting, letter mapping, or token-logprob normalization.
Ollama confidence measures distribution concentration,
`1 - H(p) / ln(N)`, **not calibrated correctness**.
Ollama also supports batched questions and image judgments with Clef models
(v0.35.1+), but this shared text-only API does not expose those features.

See the [complete Ollama sample](samples/11-OllamaLocal/README.md) and
[provider configuration](docs/configuration.md#foundry-and-ollama-providers),
[official decision guide](https://docs.ollama.com/capabilities/decision), and
[System One API reference](https://docs.ollama.com/api/systemone).

## 3. Jev: native decisions and advanced composition

Reference package: `ElBruno.AI.Decisions.Jev`. The native SDK preserves typed
question handles, structured JSON state, multiple questions per request, model
discovery, metadata, and Choice/Score/Noul results. `JevDecisionClientAdapter`
exposes the shared `IDecisionClient` API; `AddJev` registers it for DI.

Official TypeSafe endpoint: `https://api.typesafe.ai`.
Configure `Jev:ApiKey` using [user secrets](docs/configuration.md).
This community SDK is not an official TypeSafe SDK; the independent
`jevtypesafeai.com` proxy is not supported. Live TypeSafe compatibility remains
unverified. Loopback-only local Laya inference is also supported by the Jev SDK.

Start with [Hello Choice](samples/01-HelloChoice/README.md), then
[Score and Noul](samples/02-ScoreAndNoul/README.md) and
[dependency injection](samples/06-DependencyInjection/README.md).

## Use cases and runnable examples

The shared API provides `ChooseAsync`, `ScoreAsync`, and `AssessAsync`.
Read the [use-case guide](docs/use-cases.md) for examples in Foundry, Ollama,
and Jev order, and [decision semantics](docs/decisions.md) for native Jev details.

| Use case | Examples and documentation |
| --- | --- |
| Support classification and routing | [Foundry](samples/12-FoundryDecision/README.md), [Ollama](samples/11-OllamaLocal/README.md), [Jev Choice](samples/01-HelloChoice/README.md) |
| Quality grading and proposition assessment | [Shared API guide](docs/use-cases.md), [Jev Score/Noul](samples/02-ScoreAndNoul/README.md) |
| Multiple questions against shared evidence | [Parallel decisions](samples/03-ParallelDecisions/README.md) |
| Structured JSON input | [Structured state](samples/04-StructuredState/README.md) |
| Model discovery and pinning | [Jev models](samples/05-ModelsAndPinning/README.md) |
| Dependency injection and HTTP ownership | [DI sample](samples/06-DependencyInjection/README.md), [configuration](docs/configuration.md) |
| Typed decisions and middleware | [Microsoft.Extensions.AI decisions](samples/14-MEAI-Decisions/README.md), [integration guide](docs/microsoft-extensions-ai.md#microsoftextensionsai-idecisionclient-experimental) |
| Decision tools for chat agents | [MEAI tools](samples/07-MEAI-Tools/README.md), [integration guide](docs/microsoft-extensions-ai.md) |
| Route to separately configured chat models | [MEAI routing](samples/08-MEAI-Routing/README.md), shared `DecisionRoutingChatClient` |
| Review chat inputs or buffered outputs | [MEAI assessments](samples/09-MEAI-Assessments/README.md) |
| RAG relevance and reranking | [RAG sample](samples/10-RagReranking/README.md) |

Samples 01-10 use the native Jev SDK. Samples 11-12 use the shared API;
sample 13 demonstrates the Llama shared and multimodal APIs; sample 14 adapts
the shared API to experimental Microsoft.Extensions.AI typed decisions.
Do not assume native Jev features such as model discovery exist in every provider.

## Run without credentials

```powershell
dotnet run --project samples\12-FoundryDecision -- --offline
dotnet run --project samples\11-OllamaLocal -- --offline
dotnet run --project samples\14-MEAI-Decisions -- --offline
dotnet run --project samples\01-HelloChoice -- --offline
```

`--offline` uses explicitly labeled synthetic HTTP fixtures, not a model.
Missing credentials never silently select offline mode.
See [live and offline testing](docs/testing.md).

## Limits and development

Confidence is not correctness. Assessments are not guaranteed prompt-injection
protection. Calibrate automation thresholds on representative data and retain
human review for consequential decisions. The providers do not generate chat;
Microsoft.Extensions.AI routing wraps separately supplied chat clients.
Jev retry/transport policies are described in [errors and retries](docs/errors-and-retries.md)
and do not imply identical behavior in Foundry or Ollama.

Use the .NET 11 SDK pinned by `global.json` to build the repository and
run its samples. The isolated package checks also require the .NET 10 runtime.

```powershell
dotnet build ElBruno.AI.Decisions.slnx -c Release
dotnet test ElBruno.AI.Decisions.slnx -c Release --no-build
```

See [contributing](CONTRIBUTING.md), [release preparation](docs/releasing.md),
and [image provenance](images/README.md). Licensed under [MIT](LICENSE).
